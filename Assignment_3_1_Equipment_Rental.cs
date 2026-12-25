/*
Assignment 3.1 — Equipment Rental Data Model (MVP)

Topic:
A small model for estimating the cost of renting laptops and projectors.

OOP concepts:
- Abstraction: Equipment is an abstract class with an abstract cost method.
- Inheritance: Laptop and Projector are specialized Equipment classes.
- Polymorphism: the same public cost method invokes different implementations
  through CalculateBaseCost on the appropriate Equipment subtype.
- Static method: Equipment.IsValidDuration checks a duration without an object.
- Method overloading: CalculateRentalCost(int) and
  CalculateRentalCost(int, decimal) accept different parameter lists.
- Encapsulation: read-only properties protect identity and pricing.
- Association: Rental holds a reference to an Equipment object.

This is an in-memory model with sample data, not a complete rental system.
AI assistance: ChatGPT helped model the classes, draft the code and sample run.
*/

using System;

abstract class Equipment
{
    public string Id { get; }
    public string Name { get; }
    public decimal DailyRate { get; }

    protected Equipment(string id, string name, decimal dailyRate)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("ID and name are required.");

        if (dailyRate <= 0)
            throw new ArgumentException("Daily rate must be positive.");

        Id = id;
        Name = name;
        DailyRate = dailyRate;
    }

    public static bool IsValidDuration(int days)
    {
        return days > 0;
    }

    protected abstract decimal CalculateBaseCost(int days);

    // One-parameter overload.
    public decimal CalculateRentalCost(int days)
    {
        if (!IsValidDuration(days))
            throw new ArgumentException("Rental duration must be positive.");

        return CalculateBaseCost(days);
    }

    // Two-parameter overload: rental with a percentage discount.
    public decimal CalculateRentalCost(int days, decimal discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentException("Discount must be between 0 and 100.");

        decimal amount = CalculateRentalCost(days);
        return decimal.Round(amount * (1 - discountPercent / 100), 2);
    }
}

class Laptop : Equipment
{
    public int RamGb { get; }

    public Laptop(string id, string name, decimal dailyRate, int ramGb)
        : base(id, name, dailyRate)
    {
        if (ramGb <= 0)
            throw new ArgumentException("RAM must be positive.");

        RamGb = ramGb;
    }

    protected override decimal CalculateBaseCost(int days)
    {
        return DailyRate * days;
    }
}

class Projector : Equipment
{
    public decimal SetupFee { get; }

    public Projector(string id, string name, decimal dailyRate, decimal setupFee)
        : base(id, name, dailyRate)
    {
        if (setupFee < 0)
            throw new ArgumentException("Setup fee cannot be negative.");

        SetupFee = setupFee;
    }

    protected override decimal CalculateBaseCost(int days)
    {
        return DailyRate * days + SetupFee;
    }
}

class Rental
{
    public string RentalId { get; }
    public Equipment Equipment { get; }
    public int Days { get; }

    public Rental(string rentalId, Equipment equipment, int days)
    {
        if (string.IsNullOrWhiteSpace(rentalId))
            throw new ArgumentException("Rental ID is required.");

        if (!global::Equipment.IsValidDuration(days))
            throw new ArgumentException("Rental duration must be positive.");

        RentalId = rentalId;
        Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        Days = days;
    }

    public decimal TotalCost()
    {
        return Equipment.CalculateRentalCost(Days);
    }

    // Another example of method overloading.
    public decimal TotalCost(decimal discountPercent)
    {
        return Equipment.CalculateRentalCost(Days, discountPercent);
    }
}

class Program
{
    static void Check(bool condition, string description)
    {
        if (!condition)
            throw new Exception("Check failed: " + description);

        Console.WriteLine("PASS: " + description);
    }

    static void Main()
    {
        // Both subclasses are held through the same abstract base type.
        Equipment[] equipmentList =
        {
            new Laptop("EQ-001", "Business laptop", 50m, 16),
            new Projector("EQ-002", "HD projector", 40m, 20m)
        };

        Console.WriteLine("=== Equipment Rental Data Model ===");
        Console.WriteLine("\nPolymorphism and overloaded cost methods:");

        foreach (Equipment equipment in equipmentList)
        {
            Console.WriteLine(
                $"{equipment.Id} - {equipment.Name}: " +
                $"3 days = {equipment.CalculateRentalCost(3):F2} PLN; " +
                $"with 10% discount = {equipment.CalculateRentalCost(3, 10m):F2} PLN"
            );
        }

        Rental rental = new Rental("R-001", equipmentList[0], 5);
        Console.WriteLine("\nRental object:");
        Console.WriteLine($"Rental ID: {rental.RentalId}");
        Console.WriteLine($"Equipment: {rental.Equipment.Name}");
        Console.WriteLine($"Days: {rental.Days}");
        Console.WriteLine($"Total: {rental.TotalCost():F2} PLN");
        Console.WriteLine($"Total with 10% discount: {rental.TotalCost(10m):F2} PLN");

        Console.WriteLine("\nStatic method:");
        Console.WriteLine($"Is 3 days valid? {Equipment.IsValidDuration(3)}");
        Console.WriteLine($"Is 0 days valid? {Equipment.IsValidDuration(0)}");

        Console.WriteLine("\nModel checks:");
        Check(equipmentList[0].CalculateRentalCost(3) == 150m, "Laptop pricing");
        Check(equipmentList[1].CalculateRentalCost(3) == 140m, "Projector pricing");
        Check(equipmentList[0].CalculateRentalCost(3, 10m) == 135m, "Overloaded pricing");
        Check(equipmentList[1].CalculateRentalCost(3, 10m) == 126m, "Discounted projector");
        Check(rental.TotalCost(10m) == 225m, "Rental overload");
        Check(!Equipment.IsValidDuration(0), "Invalid duration");
    }
}
