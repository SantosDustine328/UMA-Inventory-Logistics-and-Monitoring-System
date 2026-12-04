namespace Uma;


public class Vegetable
{
    public int VegetableId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int ShelfLifeDays { get; set; }
}

public class Farmer
{
    public int FarmerId { get; set; }
    public string Name { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string FarmLocation { get; set; } = "";
    public string HarvestSchedule { get; set; } = "";
    public byte ReliabilityRating { get; set; }          // 0-100
    public DateTime? DeletedAt { get; set; }
}

public class Buyer
{
    public int BuyerId { get; set; }
    public string Name { get; set; } = "";
    public string BuyerType { get; set; } = "";
    public string ContactInfo { get; set; } = "";
}

public class Staff
{
    public int StaffId { get; set; }
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string Contact { get; set; } = "";
    public DateTime? DeletedAt { get; set; }
    public UserAccount? Account { get; set; }
}

public class StockIn
{
    public int StockInId { get; set; }
    public int FarmerId { get; set; }
    public int VegetableId { get; set; }
    public int StaffId { get; set; }
    public DateOnly DateReceived { get; set; }
    public double QuantityKg { get; set; }
    public string QualityGrade { get; set; } = "";
    public double PricePerKg { get; set; }

    public Farmer Farmer { get; set; } = null!;
    public Vegetable Vegetable { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
}

public class StockOut
{
    public int StockOutId { get; set; }
    public int VegetableId { get; set; }
    public int BuyerId { get; set; }
    public int StaffId { get; set; }
    public DateOnly DateSold { get; set; }
    public double QuantityKg { get; set; }
    public double PricePerKg { get; set; }

    public Vegetable Vegetable { get; set; } = null!;
    public Buyer Buyer { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
}

public class Delivery
{
    public int DeliveryId { get; set; }
    public int FarmerId { get; set; }
    public int StaffId { get; set; }
    public int? VegetableId { get; set; }                // what is being picked up (empty on older pick-ups)
    public int? TravelDays { get; set; }                 // expected trip length in days (empty on older pick-ups)
    public DateTime ScheduledTime { get; set; }
    public DateTime? ActualTime { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string VehicleUsed { get; set; } = "";
    public string? DeliveryDestination { get; set; }
    public decimal? EstimatedDistanceKm { get; set; }
    public int? EstimatedDurationMinutes { get; set; }
    public Farmer Farmer { get; set; } = null!;
    public Staff Staff { get; set; } = null!;
    public Vegetable? Vegetable { get; set; }

    // "Will spoil" when the trip is as long as the shelf life, "Risky" when it uses up half or more of it.
    // Needs Vegetable to be loaded. Empty for older pick-ups that have no vegetable or travel time.
    public string? SpoilRisk => TravelDays is int days && Vegetable is { } veg
        ? (days >= veg.ShelfLifeDays ? "Will spoil" : days * 2 >= veg.ShelfLifeDays ? "Risky" : null)
        : null;
}

public class Alert
{
    public int AlertId { get; set; }
    public int StockInId { get; set; }
    public string AlertType { get; set; } = "";
    public DateOnly DateGenerated { get; set; }
    public string Status { get; set; } = "Open";

    public StockIn StockIn { get; set; } = null!;
}

public class Reject
{
    public int RejectId { get; set; }
    public int StockInId { get; set; }
    public double QuantityKg { get; set; }
    public string Reason { get; set; } = "";
    public DateOnly DateRecorded { get; set; }

    public StockIn StockIn { get; set; } = null!;
}

public class UserAccount
{
    public int UserId { get; set; }
    public int StaffId { get; set; }
    public string Username { get; set; } = "";
    public string PinHash { get; set; } = "";
    public string Role { get; set; } = "Staff";               // Admin or Staff
    public string AccountStatus { get; set; } = "Active";     // Active or Disabled
    public int PinFailed { get; set; }
    public DateTime? LockedUntil { get; set; }
    public int LockCount { get; set; }
    public DateTime CreatedAt { get; set; } = Logic.Now();
    public DateTime UpdatedAt { get; set; } = Logic.Now();

    public Staff Staff { get; set; } = null!;
}

public class StockOutBatch
{
    public int StockOutBatchId { get; set; }
    public int StockOutId { get; set; }
    public int StockInId { get; set; }
    public decimal QuantityKg { get; set; }

    public StockOut StockOut { get; set; } = null!;
    public StockIn StockIn { get; set; } = null!;
}