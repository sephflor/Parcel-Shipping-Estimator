using System;

public class Parcel
{
    public decimal Length { get; set; }
    public decimal Width { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string ZoneCode { get; set; }
    public string Speed { get; set; }

    public Parcel(decimal length, decimal width, decimal height, decimal weight, string zoneCode, string speed)
    {
        if (length <= 0 || width <= 0 || height <= 0 || weight <= 0)
        {
            throw new ArgumentException("Dimensions and weight must be positive numbers.");
        }

        if (length > 100 || width > 100 || height > 100)
        {
            throw new ArgumentException("Parcel dimensions cannot exceed 100 units.");
        }

        Length = length;
        Width = width;
        Height = height;
        Weight = weight;
        ZoneCode = zoneCode;
        Speed = speed;
    }

    public decimal DimensionalWeight()
    {
        return (Length * Width * Height) / 100;
    }

    public decimal BillableWeight()
    {
        return Math.Max(Weight, DimensionalWeight());
    }

    public decimal ShippingCost()
    {
        decimal billableWeight = BillableWeight();
        decimal zoneMultiplier = GetZoneMultiplier(ZoneCode);
        decimal speedMultiplier = GetSpeedMultiplier(Speed);

        return billableWeight * zoneMultiplier * speedMultiplier;
    }

    private decimal GetZoneMultiplier(string zoneCode)
    {
        switch (zoneCode.ToUpper())
        {
            case "A": return 1.0m;
            case "B": return 1.2m;
            case "C": return 1.5m;
            default: throw new ArgumentException("Invalid zone code.");
        }
    }

    private decimal GetSpeedMultiplier(string speed)
    {
        switch (speed.ToLower())
        {
            case "standard": return 1.0m;
            case "express": return 1.5m;
            default: throw new ArgumentException("Invalid speed.");
        }
    }
}

public class ShippingEstimator
{
    public static void Main(string[] args)
    {
        try
        {
            decimal length = GetValidDecimal("Enter parcel length: ");
            decimal width = GetValidDecimal("Enter parcel width: ");
            decimal height = GetValidDecimal("Enter parcel height: ");
            decimal weight = GetValidDecimal("Enter parcel weight: ");

            Console.Write("Enter zone code (A, B, C): ");
            string zoneCode = Console.ReadLine();

            Console.Write("Enter speed (standard, express): ");
            string speed = Console.ReadLine();

            Parcel parcel = new Parcel(length, width, height, weight, zoneCode, speed);

            decimal shippingCost = parcel.ShippingCost();
            Console.WriteLine($"\nShipping Cost: ${shippingCost:F2}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    static decimal GetValidDecimal(string prompt)
    {
        decimal value;
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}
