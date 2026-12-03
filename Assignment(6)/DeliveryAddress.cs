#region Question 1 - DeliveryAddress Struct

public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

#endregion

#region Question 2 - Shipment Struct
public struct Shipment
{
    #region Private Fields

    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    #endregion

    #region Properties

    // Read-only from outside
    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    // Read and Write with Validation
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // Public Getter and Private Setter
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Public Read and Write
    public DeliveryAddress Destination { get; set; }

    // Calculated Property
    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    #endregion

    #region Constructor Overloading

    // Constructor 1 - Default Values
    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Constructor 2 - All Values
    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid Tracking Code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid Description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than 0");

        if (deliveryFee <= 0)
            throw new ArgumentException("Delivery Fee must be greater than 0");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = 0;

        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    #endregion
#endregion

#region Question 3 - Shipment Methods

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    #endregion













}

