using Microsoft.EntityFrameworkCore;

namespace Uma;

public record Batch(int Id, int VegetableId, string Veg, int Shelf, string Farmer, double Net, int Age)
{
    public double Left { get; set; }
    public double Ratio => (double)Age / Shelf;
    public string Status => Ratio >= 1 ? "Spoiling" : Ratio >= 0.5 ? "Sell soon" : "Fresh";
}

public record Stock(int Id, string Name, double Kg);

public static class Logic
{
    public const double LowKg = 100;
    public const int GracePeriod = 15;
    static readonly TimeZoneInfo Zone = FindZone();
    static TimeZoneInfo FindZone()
    {
        foreach (var id in new[] { "Asia/Manila", "Singapore Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.Local;
    }
    public static DateTime Now() => TimeZoneInfo.ConvertTime(DateTime.UtcNow, Zone);
    public static DateOnly Today() => DateOnly.FromDateTime(Now());

    public static async Task<List<Stock>> StockPerVeg(UmaDb db)
    {
        var vegs = await db.Vegetables.AsNoTracking().ToListAsync();
        var ins = await db.StockIns.AsNoTracking().ToListAsync();
        var outs = await db.StockOuts.AsNoTracking().ToListAsync();
        var rejects = await db.Rejects.AsNoTracking().ToListAsync();

        var vegOfBatch = ins.ToDictionary(s => s.StockInId, s => s.VegetableId);
        var received = ins.GroupBy(s => s.VegetableId).ToDictionary(g => g.Key, g => g.Sum(s => s.QuantityKg));
        var sold = outs.GroupBy(o => o.VegetableId).ToDictionary(g => g.Key, g => g.Sum(o => o.QuantityKg));
        var rejected = rejects.GroupBy(r => vegOfBatch[r.StockInId]).ToDictionary(g => g.Key, g => g.Sum(r => r.QuantityKg));

        return vegs
            .Select(v => new Stock(v.VegetableId, v.Name,
                received.GetValueOrDefault(v.VegetableId) - sold.GetValueOrDefault(v.VegetableId) - rejected.GetValueOrDefault(v.VegetableId)))
            .Where(v => v.Kg > 0)
            .OrderByDescending(v => v.Kg)
            .ToList();
    }


    public static async Task<List<Batch>> Batches(UmaDb db)
    {
        var today = Today();
        var rejected = (await db.Rejects.AsNoTracking().ToListAsync())
            .GroupBy(r => r.StockInId).ToDictionary(g => g.Key, g => g.Sum(r => r.QuantityKg));
        // How much of each batch was really sold (saved when the sale was recorded)
        var taken = (await db.StockOutBatches.AsNoTracking().ToListAsync())
            .GroupBy(a => a.StockInId).ToDictionary(g => g.Key, g => (double)g.Sum(a => a.QuantityKg));
        var rows = await db.StockIns.AsNoTracking()
            .Include(s => s.Vegetable).Include(s => s.Farmer)
            .OrderBy(s => s.DateReceived).ThenBy(s => s.StockInId)
            .ToListAsync();

        var result = new List<Batch>();
        foreach (var s in rows)
        {
            var net = s.QuantityKg - rejected.GetValueOrDefault(s.StockInId);
            var batch = new Batch(s.StockInId, s.VegetableId, s.Vegetable.Name, s.Vegetable.ShelfLifeDays,
                s.Farmer.Name, net, today.DayNumber - s.DateReceived.DayNumber)
            { Left = net - taken.GetValueOrDefault(s.StockInId) };
            if (batch.Left > 0.005) result.Add(batch);
        }
        return result;
    }

    // Splits a sale over the oldest batches first (FIFO). Returns null if the batches can't cover it.
    public static async Task<List<StockOutBatch>?> Allocate(UmaDb db, int vegetableId, double kg)
    {
        var need = Math.Round(kg, 2);
        var parts = new List<StockOutBatch>();
        foreach (var b in (await Batches(db)).Where(b => b.VegetableId == vegetableId))
        {
            if (need <= 0.004) break;
            var take = Math.Round(Math.Min(need, b.Left), 2);
            if (take <= 0) continue;
            parts.Add(new StockOutBatch { StockInId = b.Id, QuantityKg = (decimal)take });
            need = Math.Round(need - take, 2);
        }
        return need > 0.004 ? null : parts;
    }

    // Login name for a new account, e.g. "nena.cruz" (adds a number if taken)
    public static string NewUsername(UmaDb db, string name)
    {
        var text = new string(name.Trim().ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '.').ToArray());
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\.+", ".").Trim('.');
        if (text.Length == 0) text = "user";
        if (text.Length > 40) text = text[..40];

        var candidate = text;
        var n = 1;
        while (db.UserAccounts.Any(u => u.Username == candidate) || db.UserAccounts.Local.Any(u => u.Username == candidate))
            candidate = text + (++n);
        return candidate;
    }


    public static async Task SyncAlerts(UmaDb db)
    {
        var all = await db.Alerts.ToListAsync();
        var live = new HashSet<int>();

        foreach (var b in await Batches(db))
        {
            if (b.Status == "Fresh") continue;
            live.Add(b.Id);
            var mine = all.Where(a => a.StockInId == b.Id).ToList();
            var open = mine.FirstOrDefault(a => a.Status == "Open");

            if (open != null && open.AlertType != b.Status)
                open.AlertType = b.Status;
            else if (!mine.Any(a => a.AlertType == b.Status))
                db.Alerts.Add(new Alert { StockInId = b.Id, AlertType = b.Status, DateGenerated = Today(), Status = "Open" });
        }

        foreach (var a in all.Where(a => a.Status == "Open" && !live.Contains(a.StockInId)))
            a.Status = "Resolved";

        await db.SaveChangesAsync();
    }
    public static async Task SyncDeliveries(UmaDb db)
    {
        var cutoff = Now().AddMinutes(-GracePeriod);
        var overdue = await db.Deliveries
            .Where(d => d.ActualTime == null && d.Status == "Scheduled" && d.ScheduledTime < cutoff)
            .ToListAsync();

        foreach (var d in overdue) d.Status = "Delayed";
        if (overdue.Count > 0) await db.SaveChangesAsync();
    }

    // ---------- Drivers and estimated delivery time ----------
    public static readonly string[] Vehicles = { "Multicab", "Tricycle Sidecar", "Truck" };

    // Delivery destinations are limited to provinces on the Luzon mainland that a truck can reach by road (Ilocos Region, Cagayan Valley, Cordillera, Central Luzon).
    // Batanes is left out because it can only be reached by sea or air.
    public static readonly (string Region, string[] Places)[] Destinations =
    {
        ("Ilocos Region", new[] { "Ilocos Norte", "Ilocos Sur", "La Union", "Pangasinan" }),
        ("Cagayan Valley", new[] { "Cagayan", "Isabela", "Nueva Vizcaya", "Quirino" }),
        ("Cordillera (CAR)", new[] { "Abra", "Apayao", "Benguet", "Ifugao", "Kalinga", "Mountain Province" }),
        ("Central Luzon", new[] { "Aurora", "Bataan", "Bulacan", "Nueva Ecija", "Pampanga", "Tarlac", "Zambales" }),
    };
    public static bool IsValidDestination(string value) =>
        Destinations.Any(d => d.Places.Contains(value, StringComparer.Ordinal));

    // Farm locations are written like "Bustos, Bulacan": the province is the part after the last comma.
    // The Tricycle Sidecar may only be used when the destination is in the same province as the farm.
    public static bool SameProvince(string? farmLocation, string destination) =>
        string.Equals((farmLocation ?? "").Split(',').Last().Trim(), destination.Trim(), StringComparison.OrdinalIgnoreCase);

    // Only active people whose job title is "Driver" (deleted users and disabled accounts are left out)
    public static IQueryable<Staff> Drivers(UmaDb db) =>
        db.StaffMembers.Where(s => s.DeletedAt == null
            && s.Role.Trim().ToLower() == "driver"
            && (s.Account == null || s.Account.AccountStatus == "Active"));

    // Average speed (km/h) for a vehicle. Set in appsettings.json under "Logistics".
    public static double SpeedFor(IConfiguration cfg, string vehicle)
    {
        var own = cfg.GetSection("Logistics:Speeds").GetValue<double?>(vehicle);
        if (own is > 0) return own.Value;
        var fallback = cfg.GetValue<double?>("Logistics:DefaultSpeedKmh");
        return fallback is > 0 ? fallback.Value : 25;
    }

    // Extra minutes for traffic, loading and unloading
    public static int DelayAllowance(IConfiguration cfg)
    {
        var minutes = cfg.GetValue<int?>("Logistics:DelayAllowanceMinutes");
        return minutes is >= 0 ? minutes.Value : 30;
    }

    // distance / speed + allowance, rounded to the nearest 15 minutes (never less than 15). script.js uses the same rule.
    public static int EstimateMinutes(double km, double speedKmh, int allowanceMinutes)
    {
        var raw = km * 60 / speedKmh + allowanceMinutes;
        return (int)Math.Max(15, Math.Round(raw / 15, MidpointRounding.AwayFromZero) * 15);
    }

    // How many hours a driver can drive in one day. A trip longer than this needs extra days. script.js uses the same rule.
    public static double MaxDriveHours(IConfiguration cfg)
    {
        var hours = cfg.GetValue<double?>("Logistics:MaxDriveHoursPerDay");
        return hours is > 0 ? hours.Value : 10;
    }

    // Expected travel in days, counted like the form does: 0 = arrives the same day, 1 = the next day, and so on.
    public static int TravelDays(int tripMinutes, double maxDriveHours) =>
        Math.Max(0, (int)Math.Ceiling(tripMinutes / 60.0 / maxDriveHours) - 1);

    // ---------- Soft delete: deleted farmers and users can be restored for 30 days ----------
    public const int RestoreDays = 30;

    public static int DaysLeft(DateTime deletedAt) =>
        Math.Max(1, (int)Math.Ceiling((deletedAt.AddDays(RestoreDays) - Now()).TotalDays));

    // Removes records whose 30 days are over. If old stock or deliveries still use the name, the row stays hidden.
    public static async Task PurgeExpired(UmaDb db)
    {
        var cutoff = Now().AddDays(-RestoreDays);

        foreach (var farmer in await db.Farmers.Where(f => f.DeletedAt != null && f.DeletedAt < cutoff).ToListAsync())
        {
            var inUse = await db.StockIns.AnyAsync(s => s.FarmerId == farmer.FarmerId)
                     || await db.Deliveries.AnyAsync(d => d.FarmerId == farmer.FarmerId);
            if (!inUse) db.Farmers.Remove(farmer);
        }

        foreach (var member in await db.StaffMembers.Where(s => s.DeletedAt != null && s.DeletedAt < cutoff).ToListAsync())
        {
            var inUse = await db.StockIns.AnyAsync(s => s.StaffId == member.StaffId)
                     || await db.StockOuts.AnyAsync(o => o.StaffId == member.StaffId)
                     || await db.Deliveries.AnyAsync(d => d.StaffId == member.StaffId);
            if (!inUse)
            {
                var account = await db.UserAccounts.FirstOrDefaultAsync(a => a.StaffId == member.StaffId);
                if (account != null) db.UserAccounts.Remove(account);
                db.StaffMembers.Remove(member);
            }
        }

        await db.SaveChangesAsync();
    }
    public static object Out(Batch b) => new
    {
        id = b.Id,
        vegetable_id = b.VegetableId,
        veg = b.Veg,
        shelf = b.Shelf,
        farmer = b.Farmer,
        net = b.Net,
        age = b.Age,
        left = b.Left,
        ratio = b.Ratio,
        status = b.Status,
    };
}