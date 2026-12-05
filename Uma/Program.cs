using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Uma;
using System.Text.RegularExpressions;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<UmaDb>(o => o.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection"),
    sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));
builder.Services.AddHostedService<PurgeService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "uma.auth";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;   // the shop PC uses http
    o.ExpireTimeSpan = TimeSpan.FromHours(12);
    o.SlidingExpiration = true;
    o.Events.OnValidatePrincipal = async c =>
    {
        // Only check the database for pages and API calls, not for CSS/JS/images
        var path = c.HttpContext.Request.Path;
        if (!path.StartsWithSegments("/api") && !path.StartsWithSegments("/HTML")) return;

        // A deleted user, or one whose role changed, is signed out straight away
        var ok = int.TryParse(c.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
        var db = c.HttpContext.RequestServices.GetRequiredService<UmaDb>();
        var member = ok ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.StaffId == id && x.AccountStatus == "Active" && x.Staff.DeletedAt == null) : null;
        if (member == null || (member.Role == "Admin") != c.Principal!.IsInRole("Admin"))
        {
            c.RejectPrincipal();
            await c.HttpContext.SignOutAsync();
        }
    };
});
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.PropertyNamingPolicy = null);

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var seedDb = scope.ServiceProvider.GetRequiredService<UmaDb>();
    seedDb.Database.EnsureCreated();

    // Older databases get the new "deleted_at" column automatically
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('farmer', 'deleted_at') IS NULL ALTER TABLE farmer ADD deleted_at DATETIME2 NULL");
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('staff', 'deleted_at') IS NULL ALTER TABLE staff ADD deleted_at DATETIME2 NULL");

    // Older databases also get the pick-up vegetable and travel days (used for the spoilage-on-the-way warning)
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'vegetable_id') IS NULL ALTER TABLE delivery ADD vegetable_id INT NULL");
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'travel_days') IS NULL ALTER TABLE delivery ADD travel_days INT NULL");
    seedDb.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT 1 FROM sys.foreign_key_columns c WHERE c.parent_object_id = OBJECT_ID('delivery') " +
        "AND COL_NAME(c.parent_object_id, c.parent_column_id) = 'vegetable_id') ALTER TABLE delivery ADD CONSTRAINT fk_delivery_vegetable FOREIGN KEY (vegetable_id) REFERENCES vegetable(vegetable_id)");

    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'delivery_destination') IS NULL ALTER TABLE delivery ADD delivery_destination NVARCHAR(250) NULL");
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'estimated_distance_km') IS NULL ALTER TABLE delivery ADD estimated_distance_km DECIMAL(7,2) NULL");
    seedDb.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'estimated_duration_minutes') IS NULL ALTER TABLE delivery ADD estimated_duration_minutes INT NULL");

    // Brand-new database: create the first Admin so someone can log in
    if (!seedDb.StaffMembers.Any())
    {
        seedDb.StaffMembers.Add(new Staff { Name = "Nena Cruz", Role = "Owner / Admin", Contact = "0917-555-0001" });
        seedDb.SaveChanges();
    }

    // Never get locked out: if nobody is an active Admin, the first person becomes one.
    // Admins without a login account get one with the temporary PIN 1234.
    var people = seedDb.StaffMembers.Include(s => s.Account).Where(s => s.DeletedAt == null).OrderBy(s => s.StaffId).ToList();
    if (people.Count > 0 && !people.Any(s => s.Account is { Role: "Admin", AccountStatus: "Active" }))
    {
        people[0].Role = "Owner / Admin";
        if (people[0].Account != null)
        {
            people[0].Account!.Role = "Admin";
            people[0].Account!.AccountStatus = "Active";
        }
        Console.WriteLine($"No Admin found, so {people[0].Name} is now Owner / Admin.");
    }
    foreach (var s in people.Where(s => s.Account == null && Auth.IsAdminRole(s.Role)))
    {
        s.Account = new UserAccount { Username = Logic.NewUsername(seedDb, s.Name), PinHash = Auth.Hash(Auth.TempPin), Role = "Admin" };
        Console.WriteLine($"Temporary PIN for {s.Name}: {Auth.TempPin}  (change it after the first login)");
    }
    seedDb.SaveChanges();
}

app.UseAuthentication();

// One gate: who may call which API, and who may open which page.
app.Use(async (ctx, next) =>
{
    var path = ctx.Request.Path;
    var signedIn = ctx.User.Identity?.IsAuthenticated == true;
    var admin = signedIn && Auth.IsAdminUser(ctx.User);

    if (path.StartsWithSegments("/api/auth")) { await next(); return; }

    if (path.StartsWithSegments("/api"))
    {
        if (!signedIn)
        {
            ctx.Response.StatusCode = 401;
            await ctx.Response.WriteAsJsonAsync(new { error = "Please log in." });
            return;
        }
        if (!admin && !Auth.StaffMayCall(ctx.Request.Method, path.Value ?? ""))
        {
            ctx.Response.StatusCode = 403;
            await ctx.Response.WriteAsJsonAsync(new { error = "Only the Admin can do this." });
            return;
        }
    }
    else if (path.StartsWithSegments("/HTML") && !(path.Value ?? "").EndsWith("/login.html", StringComparison.OrdinalIgnoreCase))
    {
        if (!signedIn) { ctx.Response.Redirect("/HTML/login.html"); return; }
        if (!admin && !Auth.StaffMayOpen(path.Value ?? "")) { ctx.Response.Redirect("/HTML/inventory.html"); return; }
    }

    await next();
});

app.UseStaticFiles();

app.MapGet("/", () => Results.Redirect("/HTML/index.html"));

// ---------- Login ----------
app.MapGet("/api/auth/users", async (UmaDb db) =>
{
    var rows = await db.StaffMembers.AsNoTracking().Include(s => s.Account).Where(s => s.DeletedAt == null).OrderBy(s => s.Name).ToListAsync();
    return rows.Select(s => new { id = s.StaffId, name = s.Name, admin = s.Account != null && s.Account.Role == "Admin" }).ToList();
});

app.MapPost("/api/auth/login", async (Dictionary<string, JsonElement> body, UmaDb db, HttpContext ctx) =>
{
    string S(string k) => body.TryGetValue(k, out var v) ? (v.ToString() ?? "").Trim() : "";
    static string Wait(int secs) => secs < 60 ? $"{secs} second(s)" : $"{(int)Math.Ceiling(secs / 60.0)} minute(s)";
    var pin = S("pin");

    if (!int.TryParse(S("staff_id"), out var id) || !Auth.ValidPin(pin))
        return Results.BadRequest(new { error = "Choose your name and type your 4-digit PIN." });

    var member = await db.StaffMembers.Include(x => x.Account).FirstOrDefaultAsync(x => x.StaffId == id && x.DeletedAt == null);
    if (member == null) return Results.BadRequest(new { error = "Wrong name or PIN." });
    var account = member.Account;

    var now = Logic.Now();
    if (account != null && account.LockedUntil > now)
    {
        var left = (int)Math.Ceiling((account.LockedUntil.Value - now).TotalSeconds);
        return Results.Json(new { error = $"Too many wrong tries. Try again in {Wait(left)}, or ask the Admin." }, statusCode: 429);
    }
    if (account == null) return Results.BadRequest(new { error = "No PIN yet. Ask the Admin to set your PIN." });
    if (account.AccountStatus != "Active") return Results.BadRequest(new { error = "This account is disabled. Ask the Admin." });

    if (!Auth.Verify(pin, account.PinHash))
    {
        account.PinFailed++;
        string message;
        if (account.PinFailed >= Auth.MaxTries)
        {
            var lockSecs = Auth.LockFor(account.LockCount);
            account.LockedUntil = now.AddSeconds(lockSecs);
            account.LockCount++;
            account.PinFailed = 0;
            message = $"Too many wrong tries. Locked for {Wait(lockSecs)}.";
        }
        else
        {
            var triesLeft = Auth.MaxTries - account.PinFailed;
            message = $"Wrong PIN. {triesLeft} {(triesLeft == 1 ? "try" : "tries")} left.";
        }
        await db.SaveChangesAsync();
        return Results.BadRequest(new { error = message });
    }

    account.PinFailed = 0;
    account.LockCount = 0;
    account.LockedUntil = null;
    await db.SaveChangesAsync();

    var admin = account.Role == "Admin";
    var identity = new ClaimsIdentity(new[]
    {
        new Claim(ClaimTypes.NameIdentifier, member.StaffId.ToString()),
        new Claim(ClaimTypes.Name, member.Name),
        new Claim(ClaimTypes.Role, admin ? "Admin" : "Staff"),
    }, CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

    return Results.Ok(new { id = member.StaffId, name = member.Name, role = member.Role, admin, weak = Auth.WeakPin(pin) });
});

app.MapPost("/api/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync();
    return Results.Ok(new { ok = true });
});

app.MapGet("/api/auth/me", (HttpContext ctx) =>
    ctx.User.Identity?.IsAuthenticated == true
        ? Results.Ok(new { name = ctx.User.Identity!.Name, admin = Auth.IsAdminUser(ctx.User) })
        : Results.Json(new { error = "Not logged in." }, statusCode: 401));

app.MapGet("/api/meta", async (UmaDb db, IConfiguration cfg) => new
{
    farmers = await db.Farmers.AsNoTracking()
    .Where(f => f.DeletedAt == null).OrderBy(f => f.Name)
    .Select(f => new { id = f.FarmerId, name = f.Name, loc = f.FarmLocation })
    .ToListAsync(),

    vegetables = await db.Vegetables.AsNoTracking()
    .OrderBy(v => v.Name)
    .Select(v => new { id = v.VegetableId, name = v.Name, shelf = v.ShelfLifeDays })
    .ToListAsync(),

    staff = await db.StaffMembers.AsNoTracking()
    .Where(s => s.DeletedAt == null)
    .OrderBy(s => s.Name)
    .Select(s => new { id = s.StaffId, name = s.Name })
    .ToListAsync(),

    drivers = await Logic.Drivers(db).AsNoTracking().OrderBy(s => s.Name).Select(s => new { id = s.StaffId, name = s.Name }).ToListAsync(),
    destinations = Logic.Destinations.Select(d => new { region = d.Region, places = d.Places }),
    logistics = new
    {
        speeds = Logic.Vehicles.ToDictionary(v => v, v => Logic.SpeedFor(cfg, v)),
        default_speed = Logic.SpeedFor(cfg, ""),
        allowance = Logic.DelayAllowance(cfg),
        max_drive_hours = Logic.MaxDriveHours(cfg),
    },

    buyers = await db.Buyers.AsNoTracking()
    .OrderBy(b => b.Name).Select(b => new { id = b.BuyerId, name = b.Name })
    .ToListAsync(),

    batches = (await Logic.Batches(db))
    .Select(b => new { id = b.Id, name = $"{b.Veg} · {b.Farmer} · {Math.Round(b.Left, 1)} kg left" })
    .ToList(),
});

app.MapGet("/api/count", async (UmaDb db) =>
{
    await Logic.SyncAlerts(db);
    return new { alerts = await db.Alerts.CountAsync(a => a.Status == "Open") };
});

app.MapGet("/api/dashboard", async (UmaDb db) =>
{
    await Logic.SyncAlerts(db);
    var weekStart = Logic.Today().AddDays(-6);

    var rejects = await db.Rejects.AsNoTracking().Include(r => r.StockIn).ThenInclude(s => s.Vegetable)
        .Where(r => r.DateRecorded >= weekStart).ToListAsync();
    var lossVeg = rejects.GroupBy(r => r.StockIn.Vegetable.Name)
        .OrderByDescending(g => g.Sum(r => r.QuantityKg)).Take(2).Select(g => g.Key).ToList();

    var stock = await Logic.StockPerVeg(db);

    var week = await db.StockIns.AsNoTracking().Include(s => s.Farmer).Where(s => s.DateReceived >= weekStart).ToListAsync();
    var farmers = week.GroupBy(s => s.FarmerId)
        .Select(g => new { f = g.First().Farmer, kg = g.Sum(s => s.QuantityKg) })
        .OrderByDescending(x => x.kg).Take(3)
        .Select(x => new { name = x.f.Name, loc = x.f.FarmLocation, kg = x.kg }).ToList();

    var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).Include(s => s.Farmer).ToListAsync();
    var outs = await db.StockOuts.AsNoTracking().Include(o => o.Vegetable).Include(o => o.Buyer).ToListAsync();
    var activity = ins
        .Select(s => new { type = "in", d = s.DateReceived, id = s.StockInId, veg = s.Vegetable.Name, lot = "Lot #SI-" + s.StockInId, who = s.Farmer.Name, kg = s.QuantityKg })
        .Concat(outs.Select(o => new { type = "out", d = o.DateSold, id = o.StockOutId, veg = o.Vegetable.Name, lot = "Sale #SO-" + o.StockOutId, who = o.Buyer.BuyerType, kg = o.QuantityKg }))
        .OrderByDescending(a => a.d).ThenByDescending(a => a.id).Take(100)
        .Select(a => new { a.type, d = a.d.ToString("yyyy-MM-dd"), a.id, a.veg, a.lot, a.who, a.kg }).ToList();

    return new
    {
        low = Logic.LowKg,
        loss = new { kg = rejects.Sum(r => r.QuantityKg), php = rejects.Sum(r => r.QuantityKg * r.StockIn.PricePerKg) },
        lossVeg,
        alerts = await db.Alerts.CountAsync(a => a.Status == "Open"),
        stock = stock.Take(5).Select(v => new { id = v.Id, name = v.Name, kg = v.Kg }).ToList(),
        totalKg = stock.Sum(v => v.Kg),
        farmers,
        batchesWeek = week.Count,
        activity,
        total = ins.Count + outs.Count,
    };
});

app.MapGet("/api/inventory", async (UmaDb db) =>
{
    var today = Logic.Today();
    var batches = (await Logic.Batches(db)).OrderByDescending(b => b.Ratio).ToList();
    var stock = await Logic.StockPerVeg(db);
    var rejects = await db.Rejects.AsNoTracking().Include(r => r.StockIn).ThenInclude(s => s.Vegetable)
        .Where(r => r.DateRecorded == today).OrderByDescending(r => r.QuantityKg).ToListAsync();
    var received = await db.StockIns.Where(s => s.DateReceived == today).SumAsync(s => s.QuantityKg);

    return new
    {
        low = Logic.LowKg,
        fifo = batches.Select(b => Logic.Out(b)).ToList(),
        stock = stock.Select(v => new { id = v.Id, name = v.Name, kg = v.Kg, batches = batches.Count(b => b.VegetableId == v.Id) }).ToList(),
        rejects = rejects.Select(r => new { veg = r.StockIn.Vegetable.Name, kg = r.QuantityKg, reason = r.Reason }).ToList(),
        rejectKg = rejects.Sum(r => r.QuantityKg),
        receivedToday = received,
    };
});

app.MapGet("/api/farmers", async (UmaDb db) =>
{
    var farmers = await db.Farmers.AsNoTracking().Where(f => f.DeletedAt == null).ToListAsync();
    var trips = (await db.Deliveries.AsNoTracking().ToListAsync()).GroupBy(d => d.FarmerId).ToDictionary(g => g.Key, g => g.Count());
    var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).ToListAsync();

    return farmers.Select(f =>
    {
        var mine = ins.Where(s => s.FarmerId == f.FarmerId).ToList();
        var pct = (int)f.ReliabilityRating;
        return new
        {
            farmer_id = f.FarmerId,
            name = f.Name,
            contact_number = f.ContactNumber,
            farm_location = f.FarmLocation,
            harvest_schedule = f.HarvestSchedule,
            reliability_rating = f.ReliabilityRating + "%",
            pct,
            deliveries = trips.GetValueOrDefault(f.FarmerId),
            veg = string.Join(",", mine.Select(s => s.Vegetable.Name).Distinct()),
            usual = mine.Count == 0 ? (double?)null : Math.Round(mine.Average(s => s.QuantityKg)),
        };
    }).OrderByDescending(x => x.pct).ToList();
});

app.MapGet("/api/staff", async (UmaDb db) =>
{
    var now = Logic.Now();
    var rows = await db.StaffMembers.AsNoTracking().Include(s => s.Account).Where(s => s.DeletedAt == null).OrderBy(s => s.StaffId).ToListAsync();
    return rows.Select(s => new { staff_id = s.StaffId, name = s.Name, role = s.Role, contact = s.Contact, has_pin = s.Account != null, locked = s.Account != null && s.Account.LockedUntil > now }).ToList();
});

app.MapGet("/api/alerts", async (UmaDb db) =>
{
    await Logic.SyncAlerts(db);
    var batches = (await Logic.Batches(db)).ToDictionary(b => b.Id);
    var open = (await db.Alerts.AsNoTracking().Where(a => a.Status == "Open").ToListAsync())
        .Where(a => batches.ContainsKey(a.StockInId))
        .OrderByDescending(a => a.AlertType, StringComparer.Ordinal).ThenBy(a => a.AlertId).ToList();
    var now = Logic.Now();
    // Pick-ups not yet done (today or later) whose trip is too long for the vegetable
    var riskyTrips = (await db.Deliveries.AsNoTracking().Include(d => d.Farmer).Include(d => d.Vegetable)
        .Where(d => d.ActualTime == null && d.ScheduledTime >= now.Date && d.VegetableId != null && d.TravelDays != null)
        .OrderBy(d => d.ScheduledTime).ToListAsync())
        .Where(d => d.SpoilRisk != null).Take(10).ToList();
    var reminders = await db.Deliveries.AsNoTracking().Include(d => d.Farmer)
        .Where(d => d.ActualTime == null && d.ScheduledTime >= now).OrderBy(d => d.ScheduledTime).Take(2).ToListAsync();

    return new
    {
        open = open.Select(a => new { alert_id = a.AlertId, stock_in_id = a.StockInId, alert_type = a.AlertType, b = Logic.Out(batches[a.StockInId]) }).ToList(),
        low = Logic.LowKg,
        atRisk = open.Sum(a => batches[a.StockInId].Left),
        lowStock = (await Logic.StockPerVeg(db)).Where(v => v.Kg < Logic.LowKg).OrderBy(v => v.Kg)
            .Select(v => new { id = v.Id, name = v.Name, kg = v.Kg }).ToList(),
        reminders = reminders.Select(d => new { name = d.Farmer.Name, loc = d.Farmer.FarmLocation, scheduled_time = d.ScheduledTime.ToString("yyyy-MM-dd HH:mm:ss") }).ToList(),
        risky = riskyTrips.Select(d => new { name = d.Farmer.Name, veg = d.Vegetable!.Name, days = d.TravelDays, shelf = d.Vegetable.ShelfLifeDays, risk = d.SpoilRisk, scheduled_time = d.ScheduledTime.ToString("yyyy-MM-dd HH:mm:ss") }).ToList(),
    };
});

app.MapGet("/api/logistics", async (UmaDb db) =>
{
    await Logic.SyncDeliveries(db);
    var today = Logic.Today();
    var all = await db.Deliveries.AsNoTracking().Include(d => d.Farmer).Include(d => d.Staff).Include(d => d.Vegetable).OrderBy(d => d.ScheduledTime).ToListAsync();
    var now = Logic.Now();

    var routes = all
        .Where(d => (d.Status == "On time" || d.Status == "Delayed") && d.ScheduledTime >= now.Date.AddDays(-29))
        .GroupBy(d => d.Farmer.FarmLocation)
        .Select(g => new { loc = g.Key, ok = g.Count(d => d.Status == "On time"), n = g.Count() })
        .OrderByDescending(r => (double)r.ok / r.n).ToList();
    var weekStart = now.Date.AddDays(-6);

    return new
    {
        today = all.Where(d => DateOnly.FromDateTime(d.ScheduledTime) == today).Select(d => new
        {
            delivery_id = d.DeliveryId,
            farmer_id = d.FarmerId,
            staff_id = d.StaffId,
            scheduled_time = d.ScheduledTime.ToString("yyyy-MM-dd HH:mm:ss"),
            actual_time = d.ActualTime?.ToString("yyyy-MM-dd HH:mm:ss"),
            status = d.Status,
            vehicle_used = d.VehicleUsed,
            vegetable_id = d.VegetableId,
            delivery_destination = d.DeliveryDestination,
            estimated_distance_km = d.EstimatedDistanceKm,
            estimated_duration_minutes = d.EstimatedDurationMinutes,
            farmer = d.Farmer.Name,
            loc = d.Farmer.FarmLocation,
            driver = d.Staff.Name,
            veg = d.Vegetable?.Name,
            travel_days = d.TravelDays,
            risk = d.SpoilRisk,
        }).ToList(),
        routes,
        health = Math.Round(100.0 * routes.Sum(r => r.ok) / Math.Max(1, routes.Sum(r => r.n)), 1),
        delayed = all.Where(d => d.Status == "Delayed" && d.ScheduledTime >= weekStart).OrderByDescending(d => d.ScheduledTime)
            .Select(d => new
            {
                farmer = d.Farmer.Name,
                loc = d.Farmer.FarmLocation,
                mins = d.ActualTime == null ? (int?)null : (int)(d.ActualTime.Value - d.ScheduledTime).TotalMinutes,
            }).ToList(),
        runsWeek = all.Count(d => d.ScheduledTime >= weekStart && d.ScheduledTime < now.Date.AddDays(1)),
    };
});

app.MapPatch("/api/delivery/{id:int}/arrived", async (int id, UmaDb db) =>
{
    var d = await db.Deliveries.FindAsync(id);
    if (d == null) return Results.NotFound();
    if (d.ActualTime != null) return Results.BadRequest(new { error = "This pick-up is already completed." });

    d.ActualTime = Logic.Now();
    d.Status = d.ActualTime <= d.ScheduledTime.AddMinutes(Logic.GracePeriod) ? "On time" : "Delayed";
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true, status = d.Status });
});

app.MapPatch("/api/alert/{id:int}/resolve", async (int id, UmaDb db) =>
{
    var a = await db.Alerts.FindAsync(id);
    if (a == null) return Results.NotFound();
    a.Status = "Resolved";
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});


// ---------- Delete = hide for 30 days (soft delete). Restore within 30 days, then it is removed for good. ----------
app.MapDelete("/api/farmer/{id:int}", async (int id, UmaDb db) =>
{
    var farmer = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id && f.DeletedAt == null);
    if (farmer == null) return Results.NotFound(new { error = "That farmer no longer exists." });

    farmer.DeletedAt = Logic.Now();
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapDelete("/api/staff/{id:int}", async (int id, UmaDb db, HttpContext ctx) =>
{
    var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt == null);
    if (member == null) return Results.NotFound(new { error = "That user no longer exists." });

    if (ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
        return Results.BadRequest(new { error = "You can't delete your own account while you are logged in." });

    var isAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId == id && a.Role == "Admin");
    var otherAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId != id && a.Role == "Admin" && a.AccountStatus == "Active" && a.Staff.DeletedAt == null);
    if (isAdmin && !otherAdmin)
        return Results.BadRequest(new { error = "There must be at least one Admin." });

    member.DeletedAt = Logic.Now();
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapGet("/api/deleted/farmer", async (UmaDb db) =>
{
    var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);
    var rows = await db.Farmers.AsNoTracking()
        .Where(f => f.DeletedAt != null && f.DeletedAt >= cutoff)
        .OrderByDescending(f => f.DeletedAt).ToListAsync();
    return rows.Select(f => new { id = f.FarmerId, name = f.Name, detail = f.FarmLocation, days_left = Logic.DaysLeft(f.DeletedAt!.Value) }).ToList();
});

app.MapGet("/api/deleted/staff", async (UmaDb db) =>
{
    var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);
    var rows = await db.StaffMembers.AsNoTracking()
        .Where(s => s.DeletedAt != null && s.DeletedAt >= cutoff)
        .OrderByDescending(s => s.DeletedAt).ToListAsync();
    return rows.Select(s => new { id = s.StaffId, name = s.Name, detail = s.Role, days_left = Logic.DaysLeft(s.DeletedAt!.Value) }).ToList();
});

app.MapPatch("/api/farmer/{id:int}/restore", async (int id, UmaDb db) =>
{
    var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);
    var farmer = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id && f.DeletedAt != null && f.DeletedAt >= cutoff);
    if (farmer == null) return Results.NotFound(new { error = "This farmer can't be restored any more." });

    if (await db.Farmers.AnyAsync(f => f.Name == farmer.Name && f.DeletedAt == null))
        return Results.BadRequest(new { error = $"An active farmer named {farmer.Name} already exists." });

    farmer.DeletedAt = null;
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapPatch("/api/staff/{id:int}/restore", async (int id, UmaDb db) =>
{
    var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);
    var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt != null && s.DeletedAt >= cutoff);
    if (member == null) return Results.NotFound(new { error = "This user can't be restored any more." });

    if (await db.StaffMembers.AnyAsync(s => s.Name == member.Name && s.DeletedAt == null))
        return Results.BadRequest(new { error = $"An active user named {member.Name} already exists." });

    member.DeletedAt = null;
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

// ---------- Round 2: catalog + history ----------
app.MapGet("/api/catalog", async (UmaDb db) =>
{
    var usedVeg = (await db.StockIns.Select(s => s.VegetableId).ToListAsync())
        .Concat(await db.StockOuts.Select(o => o.VegetableId).ToListAsync())
        .Concat(await db.Deliveries.Where(d => d.VegetableId != null).Select(d => d.VegetableId.Value).ToListAsync()).ToHashSet();
    var usedBuyer = (await db.StockOuts.Select(o => o.BuyerId).ToListAsync()).ToHashSet();

    return new
    {
        vegetables = (await db.Vegetables.AsNoTracking().OrderBy(v => v.Name).ToListAsync())
            .Select(v => new { vegetable_id = v.VegetableId, name = v.Name, category = v.Category, shelf_life_days = v.ShelfLifeDays, in_use = usedVeg.Contains(v.VegetableId) }).ToList(),
        buyers = (await db.Buyers.AsNoTracking().OrderBy(b => b.Name).ToListAsync())
            .Select(b => new { buyer_id = b.BuyerId, name = b.Name, buyer_type = b.BuyerType, contact_info = b.ContactInfo, in_use = usedBuyer.Contains(b.BuyerId) }).ToList(),
    };
});

app.MapGet("/api/history", async (UmaDb db) =>
{
    var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).Include(s => s.Farmer)
        .OrderByDescending(s => s.DateReceived).ThenByDescending(s => s.StockInId).Take(2000).ToListAsync();
    var outs = await db.StockOuts.AsNoTracking().Include(o => o.Vegetable).Include(o => o.Buyer).Include(o => o.Staff)
        .OrderByDescending(o => o.DateSold).ThenByDescending(o => o.StockOutId).Take(2000).ToListAsync();

    return new
    {
        stock_in = ins.Select(s => new { id = s.StockInId, date = s.DateReceived.ToString("yyyy-MM-dd"), veg = s.Vegetable.Name, farmer = s.Farmer.Name, kg = s.QuantityKg, grade = s.QualityGrade, price = s.PricePerKg }).ToList(),
        sales = outs.Select(o => new { id = o.StockOutId, date = o.DateSold.ToString("yyyy-MM-dd"), veg = o.Vegetable.Name, buyer = o.Buyer.Name, kg = o.QuantityKg, price = o.PricePerKg, by = o.Staff.Name }).ToList(),
    };
});

app.MapDelete("/api/vegetable/{id:int}", async (int id, UmaDb db) =>
{
    var v = await db.Vegetables.FirstOrDefaultAsync(x => x.VegetableId == id);
    if (v == null) return Results.NotFound(new { error = "That vegetable no longer exists." });
    if (await db.StockIns.AnyAsync(s => s.VegetableId == id) || await db.StockOuts.AnyAsync(o => o.VegetableId == id) || await db.Deliveries.AnyAsync(d => d.VegetableId == id))
        return Results.BadRequest(new { error = "This vegetable has stock, sales or pick-up records, so it can't be deleted." });

    db.Vegetables.Remove(v);
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapDelete("/api/buyer/{id:int}", async (int id, UmaDb db) =>
{
    var b = await db.Buyers.FirstOrDefaultAsync(x => x.BuyerId == id);
    if (b == null) return Results.NotFound(new { error = "That buyer no longer exists." });
    if (await db.StockOuts.AnyAsync(o => o.BuyerId == id))
        return Results.BadRequest(new { error = "This buyer has sales records, so it can't be deleted." });

    db.Buyers.Remove(b);
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapDelete("/api/stock_out/{id:int}", async (int id, UmaDb db) =>
{
    var o = await db.StockOuts.FirstOrDefaultAsync(x => x.StockOutId == id);
    if (o == null) return Results.NotFound(new { error = "That sale no longer exists." });

    db.StockOutBatches.RemoveRange(await db.StockOutBatches.Where(a => a.StockOutId == id).ToListAsync());
    db.StockOuts.Remove(o);
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

app.MapDelete("/api/stock_in/{id:int}", async (int id, UmaDb db) =>
{
    var s = await db.StockIns.FirstOrDefaultAsync(x => x.StockInId == id);
    if (s == null) return Results.NotFound(new { error = "That stock-in no longer exists." });

    if (await db.StockOutBatches.AnyAsync(a => a.StockInId == id))
        return Results.BadRequest(new { error = "Part of this batch was already sold, so it can't be deleted. Delete the sale first." });

    var rejects = await db.Rejects.Where(r => r.StockInId == id).ToListAsync();
    var have = (await Logic.StockPerVeg(db)).FirstOrDefault(v => v.Id == s.VegetableId)?.Kg ?? 0;
    if (have - s.QuantityKg + rejects.Sum(r => r.QuantityKg) < -0.001)
        return Results.BadRequest(new { error = "Part of this batch was already sold, so it can't be deleted. Delete the sale first." });

    db.Alerts.RemoveRange(await db.Alerts.Where(a => a.StockInId == id).ToListAsync());
    db.Rejects.RemoveRange(rejects);
    db.StockIns.Remove(s);
    await db.SaveChangesAsync();
    return Results.Ok(new { ok = true });
});

// Delete now: ends the 30-day restore window. Unused records are removed; records with history stay hidden.
app.MapDelete("/api/deleted/{kind}/{id:int}", async (string kind, int id, UmaDb db) =>
{
    var expired = Logic.Now().AddDays(-(Logic.RestoreDays + 1));

    if (kind == "farmer")
    {
        var farmer = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id && f.DeletedAt != null);
        if (farmer == null) return Results.NotFound(new { error = "That farmer isn't in Recently deleted." });
        farmer.DeletedAt = expired;
    }
    else if (kind == "staff")
    {
        var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt != null);
        if (member == null) return Results.NotFound(new { error = "That user isn't in Recently deleted." });
        member.DeletedAt = expired;
    }
    else return Results.NotFound(new { error = "Unknown type." });

    await db.SaveChangesAsync();
    await Logic.PurgeExpired(db);
    return Results.Ok(new { ok = true });
});

app.MapPost("/api/{table}", (string table, Dictionary<string, JsonElement> body, UmaDb db, HttpContext ctx) =>
{
    // Staff always record their own name on stock-in / stock-out
    if (!Auth.IsAdminUser(ctx.User) && (table is "stock_in" or "stock_out"))
        body["staff_id"] = JsonSerializer.SerializeToElement(ctx.User.FindFirstValue(ClaimTypes.NameIdentifier));
    return Save(table, null, body, db);
});
app.MapPut("/api/{table}/{id:int}", (string table, int id, Dictionary<string, JsonElement> body, UmaDb db) => Save(table, id, body, db));

// Saves a new record (id == null) or edits an existing one. Only farmers, users, vegetables and buyers can be edited..
async Task<IResult> Save(string table, int? id, Dictionary<string, JsonElement> body, UmaDb db)
{
    if (id != null && table is not ("farmer" or "staff" or "vegetable" or "buyer" or "delivery"))
        return Results.NotFound(new { error = "This record can't be edited." });

    string S(string key) => body.TryGetValue(key, out var v) ? (v.ToString() ?? "").Trim() : "";
    IResult Bad(string message) => Results.BadRequest(new { error = message });

    IResult? Check(params string?[] errors) =>
        errors.FirstOrDefault(e => e != null) is { } message ? Bad(message) : null;

    bool Number(string key, out double n) =>
        double.TryParse(S(key), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out n);
    bool Whole(string key, out int n) =>
        int.TryParse(S(key), NumberStyles.None, CultureInfo.InvariantCulture, out n);

    string? Required(string key, string label, int max)
    {
        var v = S(key);
        if (v.Length == 0) return $"{label} is required.";
        if (v.Length > max) return $"{label} must be at most {max} characters.";
        return null;
    }

    string? PersonName(string key, string label)
    {
        var v = S(key);
        if (v.Length < 2) return $"{label} must be at least 2 characters.";
        if (v.Length > 100) return $"{label} must be at most 100 characters.";
        if (!Regex.IsMatch(v, @"^\p{L}[\p{L}\p{M}.' \-]*$")) return $"{label} can only contain letters, spaces and . ' -";
        return null;
    }

    // Plain text such as a vegetable name, category or buyer type: letters, spaces and . ' ( ) / & -
    string? Label(string key, string label, int max)
    {
        var v = S(key);
        if (v.Length < 2) return $"{label} must be at least 2 characters.";
        if (v.Length > max) return $"{label} must be at most {max} characters.";
        if (!Regex.IsMatch(v, @"^\p{L}[\p{L}\p{M}.'()/& \-]*$")) return $"{label} can only contain letters, spaces and . ' ( ) / & -";
        return null;
    }

    // If a category (or buyer type) already exists with different capital letters, reuse that spelling,
    // so the filters never show both "Leafy" and "leafy". A new one starts with a capital letter.
    async Task<string> SameSpelling(IQueryable<string> existing, string value)
    {
        var match = (await existing.Distinct().ToListAsync()).FirstOrDefault(x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase));
        return match ?? char.ToUpper(value[0]) + value[1..];
    }

    // Buyer contact: a mobile number, a landline number or an email address
    string? BuyerContact(string key, out string formatted)
    {
        var raw = S(key);
        formatted = raw;
        if (raw.Length == 0) return "Contact info is required.";
        if (raw.Length > 100) return "Contact info must be at most 100 characters.";
        if (Regex.IsMatch(raw, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { formatted = raw.ToLowerInvariant(); return null; }
        if (Phone(key, "Contact info", out var mobile) == null) { formatted = mobile; return null; }
        var digits = new string(raw.Where(char.IsDigit).ToArray());
        if (Regex.IsMatch(raw, @"^[0-9+()\- ]+$") && digits.Length >= 7 && digits.Length <= 11) return null;
        return "Contact info must be a mobile number (like 0912-345-6789), a landline number, or an email address.";
    }

    string? Phone(string key, string label, out string formatted)
    {
        formatted = "";
        var digits = new string(S(key).Where(char.IsDigit).ToArray());
        if (digits.StartsWith("63") && digits.Length == 12) digits = "0" + digits[2..];

        if (!Regex.IsMatch(S(key), @"^[0-9+()\- ]+$") || digits.Length != 11 || !digits.StartsWith("09"))
            return $"{label} must be an 11-digit number starting with 09, e.g. 09123456789.";

        formatted = $"{digits[..4]}-{digits[4..7]}-{digits[7..]}";
        return null;
    }

    string? Amount(string key, string label, double max, out double value)
    {
        if (!Number(key, out value) || value <= 0) return $"{label} must be a number greater than 0.";
        if (value > max) return $"{label} can't be more than {max:N0}.";
        value = Math.Round(value, 2);
        return null;
    }

    string? PastDate(string key, string label, int maxDaysBack, out DateOnly date)
    {
        if (!DateOnly.TryParse(S(key), CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return $"{label} is not a valid date.";
        var today = Logic.Today();
        if (date > today) return $"{label} can't be in the future.";
        if (date < today.AddDays(-maxDaysBack)) return $"{label} can't be more than {maxDaysBack} days ago.";
        return null;
    }

    string? OneOf(string key, string label, params string[] allowed) =>
        allowed.Contains(S(key)) ? null : $"{label} must be one of: {string.Join(", ", allowed)}.";

    try
    {
        switch (table)
        {
            case "farmer":
                {
                    if (Check(PersonName("name", "Name"),
                              Phone("contact_number", "Contact number", out var phone),
                              Required("farm_location", "Farm location", 150),
                              Required("harvest_schedule", "Harvest schedule", 100)) is { } fail) return fail;

                    var rating = Regex.Match(S("reliability_rating"), @"^(\d{1,3})\s*%?$");
                    if (!rating.Success || int.Parse(rating.Groups[1].Value) > 100)
                        return Bad("Reliability rating must be a number from 0 to 100.");

                    var name = S("name");
                    if (await db.Farmers.AnyAsync(f => f.Name == name && f.FarmerId != id && f.DeletedAt == null)) return Bad("A farmer with that name already exists.");

                    var farmer = id == null ? new Farmer() : await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id.Value && f.DeletedAt == null);
                    if (farmer == null) return Results.NotFound(new { error = "That farmer no longer exists." });

                    farmer.Name = name;
                    farmer.ContactNumber = phone;
                    farmer.FarmLocation = S("farm_location");
                    farmer.HarvestSchedule = S("harvest_schedule");
                    farmer.ReliabilityRating = byte.Parse(rating.Groups[1].Value);
                    if (id == null) db.Farmers.Add(farmer);
                    break;
                }

            case "staff":
                {
                    var pin = S("pin");
                    string? pinError = pin.Length == 0 ? (id == null ? "PIN is required." : null)
                        : !Auth.ValidPin(pin) ? "PIN must be exactly 4 digits."
                        : Auth.WeakPin(pin) ? "That PIN is too easy to guess (like 1234 or 1111). Choose another." : null;

                    if (Check(PersonName("name", "Name"),
                              Required("role", "Role", 100),
                              Phone("contact", "Contact", out var phone),
                              pinError) is { } fail) return fail;

                    var name = S("name");
                    if (await db.StaffMembers.AnyAsync(s => s.Name == name && s.StaffId != id && s.DeletedAt == null)) return Bad("A user with that name already exists.");

                    var member = id == null ? new Staff() : await db.StaffMembers.Include(s => s.Account).FirstOrDefaultAsync(s => s.StaffId == id.Value && s.DeletedAt == null);
                    if (member == null) return Results.NotFound(new { error = "That user no longer exists." });

                    // The job title decides the access level: Owner / Manager / Admin = Admin, everything else = Staff
                    var level = Auth.IsAdminRole(S("role")) ? "Admin" : "Staff";
                    if (id != null && member.Account?.Role == "Admin" && level != "Admin")
                    {
                        var otherAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId != member.StaffId && a.Role == "Admin" && a.AccountStatus == "Active" && a.Staff.DeletedAt == null);
                        if (!otherAdmin) return Bad("There must be at least one Admin.");
                    }

                    member.Name = name;
                    member.Role = S("role");
                    member.Contact = phone;

                    if (member.Account == null)
                    {
                        if (pin.Length > 0)
                            member.Account = new UserAccount { Username = Logic.NewUsername(db, name), PinHash = Auth.Hash(pin), Role = level };
                    }
                    else
                    {
                        member.Account.Role = level;
                        member.Account.LockCount = 0;
                        member.Account.UpdatedAt = Logic.Now();
                        if (pin.Length > 0)
                        {
                            member.Account.PinHash = Auth.Hash(pin);
                            member.Account.PinFailed = 0;
                            member.Account.LockedUntil = null;   // a new PIN also unlocks the account
                        }
                    }
                    if (id == null) db.StaffMembers.Add(member);
                    break;
                }
            case "vegetable":
                {
                    if (Check(Label("name", "Name", 100),
                              Label("category", "Category", 50),
                              Whole("shelf_life_days", out var shelf) && shelf >= 1 && shelf <= 365 ? null : "Shelf life must be a whole number from 1 to 365 days.") is { } fail) return fail;

                    var name = S("name");
                    if (await db.Vegetables.AnyAsync(v => v.Name == name && v.VegetableId != id)) return Bad("A vegetable with that name already exists.");

                    var veg = id == null ? new Vegetable() : await db.Vegetables.FirstOrDefaultAsync(v => v.VegetableId == id.Value);
                    if (veg == null) return Results.NotFound(new { error = "That vegetable no longer exists." });

                    veg.Name = name;
                    veg.Category = await SameSpelling(db.Vegetables.Select(v => v.Category), S("category"));
                    veg.ShelfLifeDays = shelf;
                    if (id == null) db.Vegetables.Add(veg);
                    break;
                }

            case "buyer":
                {
                    if (Check(PersonName("name", "Name"),
                              Label("buyer_type", "Buyer type", 50),
                              BuyerContact("contact_info", out var contact)) is { } fail) return fail;

                    var name = S("name");
                    if (await db.Buyers.AnyAsync(b => b.Name == name && b.BuyerId != id)) return Bad("A buyer with that name already exists.");

                    var buyer = id == null ? new Buyer() : await db.Buyers.FirstOrDefaultAsync(b => b.BuyerId == id.Value);
                    if (buyer == null) return Results.NotFound(new { error = "That buyer no longer exists." });

                    buyer.Name = name;
                    buyer.BuyerType = await SameSpelling(db.Buyers.Select(b => b.BuyerType), S("buyer_type"));
                    buyer.ContactInfo = contact;
                    if (id == null) db.Buyers.Add(buyer);
                    break;
                }
            case "stock_in":
                {
                    if (!Whole("farmer_id", out var farmerId) || !await db.Farmers.AnyAsync(f => f.FarmerId == farmerId && f.DeletedAt == null))
                        return Bad("Please choose a farmer.");
                    if (!Whole("vegetable_id", out var vegId) || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId))
                        return Bad("Please choose a vegetable.");
                    if (!Whole("staff_id", out var staffId) || !await db.StaffMembers.AnyAsync(s => s.StaffId == staffId && s.DeletedAt == null))
                        return Bad("Please choose who received it.");

                    if (Check(Amount("quantity_kg", "Quantity", 10000, out var kg),
                              Amount("price_per_kg", "Price per kg", 1000, out var price),
                              PastDate("date_received", "Date received", 30, out var received),
                              OneOf("quality_grade", "Quality grade", "A", "B", "C")) is { } fail) return fail;

                    db.StockIns.Add(new StockIn
                    {
                        FarmerId = farmerId,
                        VegetableId = vegId,
                        StaffId = staffId,
                        DateReceived = received,
                        QuantityKg = kg,
                        QualityGrade = S("quality_grade"),
                        PricePerKg = price,
                    });
                    break;
                }

            case "stock_out":
                {
                    if (!Whole("vegetable_id", out var vegId) || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId))
                        return Bad("Please choose a vegetable.");
                    if (!Whole("buyer_id", out var buyerId) || !await db.Buyers.AnyAsync(b => b.BuyerId == buyerId))
                        return Bad("Please choose a buyer.");
                    if (!Whole("staff_id", out var staffId) || !await db.StaffMembers.AnyAsync(s => s.StaffId == staffId && s.DeletedAt == null))
                        return Bad("Please choose who handled it.");

                    if (Check(Amount("quantity_kg", "Quantity", 10000, out var kg),
                              Amount("price_per_kg", "Price per kg", 1000, out var price),
                              PastDate("date_sold", "Date sold", 30, out var sold)) is { } fail) return fail;

                    var have = (await Logic.StockPerVeg(db)).FirstOrDefault(v => v.Id == vegId)?.Kg ?? 0;
                    if (kg > Math.Round(have, 2)) return Bad($"Only {Math.Round(have, 1)} kg in stock.");

                    var parts = await Logic.Allocate(db, vegId, kg);
                    if (parts == null) return Bad("Not enough stock in the available batches.");

                    var sale = new StockOut
                    {
                        VegetableId = vegId,
                        BuyerId = buyerId,
                        StaffId = staffId,
                        DateSold = sold,
                        QuantityKg = kg,
                        PricePerKg = price,
                    };
                    foreach (var part in parts) part.StockOut = sale;
                    db.StockOuts.Add(sale);
                    db.StockOutBatches.AddRange(parts);
                    break;
                }

            case "delivery":
                {
                    if (!Whole("farmer_id", out var farmerId))
                        return Bad("Please choose a farmer.");
                    var farm = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == farmerId && f.DeletedAt == null);
                    if (farm == null)
                        return Bad("Please choose a farmer.");
                    if (!Whole("staff_id", out var staffId) || !await Logic.Drivers(db).AnyAsync(s => s.StaffId == staffId))
                        return Bad("Please choose a driver. Only active users with the Driver role can be assigned.");
                    if (OneOf("vehicle_used", "Vehicle", "Multicab", "Tricycle Sidecar", "Truck") is { } vehicleError)
                        return Bad(vehicleError);
                    if (!Whole("vegetable_id", out var vegId) || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId))
                        return Bad("Please choose the vegetable being picked up.");
                    if (S("delivery_destination").Length == 0)
                        return Bad("Please choose a delivery destination.");
                    if (!Logic.IsValidDestination(S("delivery_destination")))
                        return Bad("Delivery destination must be a province in Northern or Central Luzon. Please choose one from the list.");
                    if (S("vehicle_used") == "Tricycle Sidecar" && !Logic.SameProvince(farm.FarmLocation, S("delivery_destination")))
                        return Bad("The Tricycle Sidecar can only be used inside the same province as the farm. Choose a Multicab or Truck for this destination.");
                    if (Check(Amount("estimated_distance_km", "Estimated distance", 1000, out var km)) is { } fail) return fail;
                    if (!DateTime.TryParse(S("scheduled_time"), CultureInfo.InvariantCulture, DateTimeStyles.None, out var when))
                        return Bad("Scheduled time is not valid.");
                    var now = Logic.Now();
                    if (when < now.AddDays(-7) || when > now.AddDays(90))
                        return Bad("Scheduled time must be within the last 7 days and the next 90 days.");

                    var minutes = Logic.EstimateMinutes(km, Logic.SpeedFor(app.Configuration, S("vehicle_used")), Logic.DelayAllowance(app.Configuration));
                    var travelDays = Logic.TravelDays(minutes, Logic.MaxDriveHours(app.Configuration));   // worked out from the trip duration, not typed in

                    var trip = id == null ? new Delivery() : await db.Deliveries.FirstOrDefaultAsync(x => x.DeliveryId == id.Value);
                    if (trip == null) return Results.NotFound(new { error = "That pick-up no longer exists." });
                    if (id != null && trip.ActualTime != null) return Bad("This pick-up is already completed, so it can't be edited.");

                    trip.FarmerId = farmerId;
                    trip.StaffId = staffId;
                    trip.VegetableId = vegId;
                    trip.TravelDays = travelDays;
                    trip.ScheduledTime = when;
                    trip.VehicleUsed = S("vehicle_used");
                    trip.DeliveryDestination = S("delivery_destination");
                    trip.EstimatedDistanceKm = (decimal)km;
                    trip.EstimatedDurationMinutes = minutes;
                    trip.Status = "Scheduled";
                    if (id == null) db.Deliveries.Add(trip);
                    break;
                }

            case "reject":
                {
                    if (!Whole("stock_in_id", out var batchId)) return Bad("Please choose a batch.");
                    if (Check(Amount("quantity_kg", "Reject weight", 10000, out var kg),
                              Required("reason", "Reason", 200)) is { } fail) return fail;

                    var batch = (await Logic.Batches(db)).FirstOrDefault(b => b.Id == batchId);
                    if (batch == null) return Bad("That batch is no longer on the floor.");
                    if (kg > Math.Round(batch.Left, 2)) return Bad($"Only {Math.Round(batch.Left, 1)} kg is left in that batch.");

                    db.Rejects.Add(new Reject { StockInId = batch.Id, QuantityKg = kg, Reason = S("reason"), DateRecorded = Logic.Today() });
                    break;
                }

            default:
                return Results.NotFound(new { error = "Unknown table" });
        }

        await db.SaveChangesAsync();
        return Results.Ok(new { ok = true });
    }
    catch (Exception)
    {
        return Bad("Could not save. Please check your input and try again.");
    }
}

app.Run();