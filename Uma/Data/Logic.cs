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

    // Vegetable categories with the shelf life (in days) that is realistic without a cold room. The server and the form both use this.
    public static readonly (string Name, int Min, int Max, string Examples)[] VegetableCategories =
    {
        ("Leafy", 1, 7, "pechay, kangkong, lettuce, mustasa"),
        ("Cabbage family", 3, 30, "cabbage, cauliflower, broccoli"),
        ("Fruiting", 2, 14, "tomato, eggplant, ampalaya, sili, okra"),
        ("Legume", 2, 10, "sitaw, green beans, peas"),
        ("Gourd & squash", 3, 60, "upo, sayote, patola, kalabasa"),
        ("Root & tuber", 3, 60, "carrots, radish, potato, camote"),
        ("Bulb & allium", 3, 90, "onion, garlic, spring onion"),
        ("Herb & spice", 2, 30, "basil, lemongrass, ginger"),
    };

    // Vegetables that can be added to the catalog (so the list never gets random names). Each has its category and a usual shelf life in days.
    // To allow another vegetable, add a line here: ("Name", "Category", usual days). The days must fit the category's range above.
    public static readonly (string Name, string Category, int Days)[] KnownVegetables =
    {
        ("Pechay", "Leafy", 4),
        ("Kangkong", "Leafy", 3),
        ("Lettuce", "Leafy", 5),
        ("Mustasa", "Leafy", 4),
        ("Cabbage", "Cabbage family", 14),
        ("Cauliflower", "Cabbage family", 14),
        ("Broccoli", "Cabbage family", 5),
        ("Tomato", "Fruiting", 7),
        ("Eggplant", "Fruiting", 7),
        ("Ampalaya", "Fruiting", 7),
        ("Siling labuyo", "Fruiting", 7),
        ("Siling haba", "Fruiting", 7),
        ("Bell pepper", "Fruiting", 10),
        ("Okra", "Fruiting", 5),
        ("Cucumber", "Fruiting", 7),
        ("Sweet corn", "Fruiting", 3),
        ("Sitaw", "Legume", 5),
        ("Baguio beans", "Legume", 7),
        ("Sigarilyas", "Legume", 4),
        ("Green peas", "Legume", 7),
        ("Upo", "Gourd & squash", 7),
        ("Kalabasa", "Gourd & squash", 30),
        ("Sayote", "Gourd & squash", 14),
        ("Patola", "Gourd & squash", 5),
        ("Kundol", "Gourd & squash", 30),
        ("Carrots", "Root & tuber", 21),
        ("Labanos", "Root & tuber", 10),
        ("Potato", "Root & tuber", 30),
        ("Camote", "Root & tuber", 14),
        ("Kamoteng kahoy", "Root & tuber", 7),
        ("Gabi", "Root & tuber", 14),
        ("Ube", "Root & tuber", 30),
        ("Red onion", "Bulb & allium", 45),
        ("White onion", "Bulb & allium", 45),
        ("Garlic", "Bulb & allium", 60),
        ("Spring onion", "Bulb & allium", 7),
        ("Ginger", "Herb & spice", 21),
    };

    // Other names people used for the same vegetable (the key is lower case). Old records with these names are tidied up automatically.
    static readonly Dictionary<string, string> VegetableAliases = new()
    {
        ["squash"] = "Kalabasa",
        ["pumpkin"] = "Kalabasa",
        ["winter melon"] = "Kundol",
        ["wax gourd"] = "Kundol",
        ["carrot"] = "Carrots",
        ["karot"] = "Carrots",
        ["bitter gourd"] = "Ampalaya",
        ["bitter melon"] = "Ampalaya",
        ["amargoso"] = "Ampalaya",
        ["string beans"] = "Sitaw",
        ["string bean"] = "Sitaw",
        ["long beans"] = "Sitaw",
        ["long bean"] = "Sitaw",
        ["yardlong beans"] = "Sitaw",
        ["yard long beans"] = "Sitaw",
        ["green beans"] = "Baguio beans",
        ["green bean"] = "Baguio beans",
        ["bean"] = "Baguio beans",
        ["beans"] = "Baguio beans",
        ["baguio bean"] = "Baguio beans",
        ["chayote"] = "Sayote",
        ["bottle gourd"] = "Upo",
        ["calabash"] = "Upo",
        ["radish"] = "Labanos",
        ["white radish"] = "Labanos",
        ["daikon"] = "Labanos",
        ["sweet potato"] = "Camote",
        ["kamote"] = "Camote",
        ["cassava"] = "Kamoteng kahoy",
        ["cassava root"] = "Kamoteng kahoy",
        ["taro"] = "Gabi",
        ["water spinach"] = "Kangkong",
        ["swamp cabbage"] = "Kangkong",
        ["mustard"] = "Mustasa",
        ["mustard greens"] = "Mustasa",
        ["mustard green"] = "Mustasa",
        ["napa cabbage"] = "Chinese cabbage",
        ["napa"] = "Chinese cabbage",
        ["wombok"] = "Chinese cabbage",
        ["petsay"] = "Chinese cabbage",
        ["bok choy"] = "Pechay",
        ["pak choi"] = "Pechay",
        ["petchay"] = "Pechay",
        ["pepper"] = "Bell pepper",
        ["sweet pepper"] = "Bell pepper",
        ["capsicum"] = "Bell pepper",
        ["green pepper"] = "Bell pepper",
        ["red pepper"] = "Bell pepper",
        ["chili"] = "Siling labuyo",
        ["chilli"] = "Siling labuyo",
        ["hot pepper"] = "Siling labuyo",
        ["chili pepper"] = "Siling labuyo",
        ["sili"] = "Siling labuyo",
        ["green chili"] = "Siling haba",
        ["finger chili"] = "Siling haba",
        ["corn"] = "Sweet corn",
        ["mais"] = "Sweet corn",
        ["maize"] = "Sweet corn",
        ["pea"] = "Green peas",
        ["peas"] = "Green peas",
        ["garden peas"] = "Green peas",
        ["onion"] = "Red onion",
        ["sibuyas"] = "Red onion",
        ["bombay"] = "Red onion",
        ["bawang"] = "Garlic",
        ["scallion"] = "Spring onion",
        ["scallions"] = "Spring onion",
        ["green onion"] = "Spring onion",
        ["green onions"] = "Spring onion",
        ["sibuyas dahon"] = "Spring onion",
        ["leek"] = "Leeks",
        ["shallot"] = "Shallots",
        ["lemon grass"] = "Lemongrass",
        ["tanglad"] = "Lemongrass",
        ["coriander"] = "Cilantro",
        ["wansoy"] = "Cilantro",
        ["luya"] = "Ginger",
        ["luyang dilaw"] = "Turmeric",
        ["tumeric"] = "Turmeric",
        ["balanoy"] = "Basil",
        ["sweet basil"] = "Basil",
        ["kamatis"] = "Tomato",
        ["talong"] = "Eggplant",
        ["aubergine"] = "Eggplant",
        ["brinjal"] = "Eggplant",
        ["repolyo"] = "Cabbage",
        ["patatas"] = "Potato",
        ["irish potato"] = "Potato",
        ["kamote tops"] = "Camote tops",
        ["camote leaves"] = "Camote tops",
        ["sweet potato tops"] = "Camote tops",
        ["talbos ng kamote"] = "Camote tops",
        ["malunggay"] = "Malunggay leaves",
        ["moringa"] = "Malunggay leaves",
        ["romaine"] = "Lettuce",
        ["iceberg"] = "Lettuce",
        ["iceberg lettuce"] = "Lettuce",
        ["romaine lettuce"] = "Lettuce",
        ["pipino"] = "Cucumber",
        ["ladies finger"] = "Okra",
        ["lady's finger"] = "Okra",
        ["beet"] = "Beetroot",
    };

    // Finds the vegetable on the list that a name stands for: the same name, a plural ("Tomatoes"), a name with a note ("Pechay (Baguio)") or a known alias ("Squash").
    // Name is null when there is no match.
    public static (string Name, string Category, int Days) MatchKnownVegetable(string? text)
    {
        var key = string.Join(" ", (text ?? "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var noBrackets = string.Join(" ", key.Replace("(", " ").Replace(")", " ").Split(' ', StringSplitOptions.RemoveEmptyEntries));   // "Pechay (Baguio)" -> "pechay baguio"
        var withoutNote = key.Contains('(') ? key[..key.IndexOf('(')].Trim() : key;                                                     // "Pechay (Baguio)" -> "pechay"
        foreach (var word in new[] { key, noBrackets, withoutNote })
        {
            if (word.Length == 0) continue;
            foreach (var form in new[] { word, word.EndsWith("es") ? word[..^2] : word, word.EndsWith('s') ? word[..^1] : word })
            {
                var byName = KnownVegetables.FirstOrDefault(v => string.Equals(v.Name, form, StringComparison.OrdinalIgnoreCase));
                if (byName.Name != null) return byName;
                if (VegetableAliases.TryGetValue(form, out var official)) return KnownVegetables.First(v => v.Name == official);
            }
        }
        return default;
    }

    // Gives the vegetables that are already in the database the name, category and shelf life of the current vegetable list, automatically.
    // - "Squash" becomes "Kalabasa", "Carrot" becomes "Carrots", and so on; stock records follow because they point to the vegetable, not to its name.
    // - Two old rows for the same vegetable are merged into one (their stock, sales and pick-ups are moved over).
    // - A shelf life outside the realistic range for the category is moved to the nearest end of the range.
    // - Names that are not on the list are left alone and only reported. Safe to run on every start: when nothing is left to tidy, nothing changes.
    public static List<string> TidyVegetables(UmaDb db)
    {
        var notes = new List<string>();
        var all = db.Vegetables.OrderBy(v => v.VegetableId).ToList();
        var matched = all.Select(v => (Row: v, Known: MatchKnownVegetable(v.Name))).ToList();

        foreach (var v in matched.Where(x => x.Known.Name == null))
            notes.Add($"Not on the vegetable list, left as it is: {v.Row.Name}");

        // 1) merge rows that stand for the same vegetable
        foreach (var group in matched.Where(m => m.Known.Name != null).GroupBy(m => m.Known.Name).Where(g => g.Count() > 1).ToList())
        {
            var keeper = (group.FirstOrDefault(m => m.Row.Name == group.Key).Row ?? group.First().Row);
            foreach (var extra in group.Where(m => m.Row.VegetableId != keeper.VegetableId).Select(m => m.Row))
            {
                foreach (var row in db.StockIns.Where(r => r.VegetableId == extra.VegetableId).ToList()) row.VegetableId = keeper.VegetableId;
                foreach (var row in db.StockOuts.Where(r => r.VegetableId == extra.VegetableId).ToList()) row.VegetableId = keeper.VegetableId;
                foreach (var row in db.Deliveries.Where(r => r.VegetableId == extra.VegetableId).ToList()) row.VegetableId = keeper.VegetableId;
                db.SaveChanges();
                db.Vegetables.Remove(extra);
                db.SaveChanges();
                notes.Add($"Merged \"{extra.Name}\" into \"{keeper.Name}\"");
                matched.RemoveAll(m => m.Row.VegetableId == extra.VegetableId);
            }
        }

        // 2) rename, set the category and keep the shelf life realistic
        foreach (var m in matched.Where(x => x.Known.Name != null))
        {
            var v = m.Row;
            var rule = VegetableCategories.First(c => c.Name == m.Known.Category);
            if (v.Name != m.Known.Name) { notes.Add($"Renamed \"{v.Name}\" to \"{m.Known.Name}\""); v.Name = m.Known.Name; }
            if (v.Category != rule.Name) { notes.Add($"{v.Name}: category {v.Category} -> {rule.Name}"); v.Category = rule.Name; }
            var days = Math.Clamp(v.ShelfLifeDays, rule.Min, rule.Max);
            if (days != v.ShelfLifeDays) { notes.Add($"{v.Name}: shelf life {v.ShelfLifeDays} -> {days} days"); v.ShelfLifeDays = days; }
        }
        db.SaveChanges();
        return notes;
    }

    public static readonly string[] BuyerTypes =
    {
        "Public market", "Sari-sari store", "Restaurant / Carinderia", "Grocery / Supermarket",
        "Wholesaler / Trader", "Hotel / Catering", "School / Hospital / Institution", "Individual / Household",
    };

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