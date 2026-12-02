//Q1

//A class is a reference type
//A struct is a value type
//Classes support inheritance
//Structs do not support class inheritance
//Classes are suitable for complex objects, while structs are suitable for small data objects




//Because classes support inheritance, polymorphism, and better code organization



//Q2


//a)Shipment
//b)ExpressShipment
//c)The TrackingCode property
//d)Because inheritance allows code reuse, reduces duplication, and makes the program easier to maintain


//Q3)




//using System;

//// ===============================
//// 1. DeliveryAddress Struct
//// ===============================

//public struct DeliveryAddress
//{
//    public string Street { get; set; }
//    public string City { get; set; }

//    public DeliveryAddress(string street, string city)
//    {
//        Street = street;
//        City = city;
//    }

//    public override string ToString()
//    {
//        return Street + ", " + City;
//    }
//}

//// ===============================
//// 2. Shipment Parent Class
//// ===============================

//public class Shipment
//{
//    private string trackingCode;
//    private string description;
//    private decimal weight;
//    private decimal deliveryFee;

//    public string TrackingCode
//    {
//        get { return trackingCode; }
//        set
//        {
//            if (string.IsNullOrWhiteSpace(value))
//                throw new ArgumentException("Invalid Tracking Code");

//            trackingCode = value;
//        }
//    }

//    public string Description
//    {
//        get { return description; }
//        set
//        {
//            if (string.IsNullOrWhiteSpace(value))
//                throw new ArgumentException("Invalid Description");

//            description = value;
//        }
//    }

//    public decimal Weight
//    {
//        get { return weight; }
//        set
//        {
//            if (value <= 0)
//                throw new ArgumentException("Weight must be greater than 0");

//            weight = value;
//        }
//    }

//    public decimal DeliveryFee
//    {
//        get { return deliveryFee; }
//        set
//        {
//            if (value < 0)
//                throw new ArgumentException("Delivery Fee cannot be negative");

//            deliveryFee = value;
//        }
//    }

//    public DeliveryAddress Destination { get; set; }

//    // Constructor Overloading

//    public Shipment()
//        : this("Unknown", "Unknown", 1, 0,
//              new DeliveryAddress("Unknown", "Unknown"))
//    {
//    }

//    public Shipment(string code, string desc,
//        decimal weight, decimal fee)
//        : this(code, desc, weight, fee,
//              new DeliveryAddress("Unknown", "Unknown"))
//    {
//    }

//    public Shipment(string code, string desc,
//        decimal weight, decimal fee, DeliveryAddress destination)
//    {
//        TrackingCode = code;
//        Description = desc;
//        Weight = weight;
//        DeliveryFee = fee;
//        Destination = destination;
//    }

//    // Estimated Cost

//    public virtual decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5);
//        }
//    }

//    // Update Delivery Fee

//    public void UpdateDeliveryFee(decimal newFee)
//    {
//        DeliveryFee = newFee;
//    }

//    // Print Shipment

//    public virtual void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code : " + TrackingCode);
//        Console.WriteLine("Description   : " + Description);
//        Console.WriteLine("Weight        : " + Weight + " KG");
//        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
//        Console.WriteLine("Destination   : " + Destination);
//        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
//    }
//}

//// ===============================
//// 3. StandardShipment
//// ===============================

//public class StandardShipment : Shipment
//{
//    public StandardShipment(
//        string code,
//        string desc,
//        decimal weight,
//        decimal fee,
//        DeliveryAddress destination)
//        : base(code, desc, weight, fee, destination)
//    {
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nStandard Shipment");
//        base.PrintShipment();
//    }
//}

//// ===============================
//// 4. ExpressShipment
//// ===============================

//public class ExpressShipment : Shipment
//{
//    private decimal extraFee;

//    public decimal ExtraFee
//    {
//        get { return extraFee; }
//        set
//        {
//            if (value < 0)
//                throw new ArgumentException("Extra Fee cannot be negative");

//            extraFee = value;
//        }
//    }

//    public ExpressShipment(
//        string code,
//        string desc,
//        decimal weight,
//        decimal fee,
//        DeliveryAddress destination,
//        decimal extraFee)
//        : base(code, desc, weight, fee, destination)
//    {
//        ExtraFee = extraFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + ExtraFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nExpress Shipment");
//        base.PrintShipment();
//        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
//    }
//}

//// ===============================
//// 5. InternationalShipment
//// ===============================

//public class InternationalShipment : Shipment
//{
//    private string destinationCountry;
//    private decimal customsFee;

//    public string DestinationCountry
//    {
//        get { return destinationCountry; }
//        set
//        {
//            if (string.IsNullOrWhiteSpace(value))
//                throw new ArgumentException("Invalid Country");

//            destinationCountry = value;
//        }
//    }

//    public decimal CustomsFee
//    {
//        get { return customsFee; }
//        set
//        {
//            if (value < 0)
//                throw new ArgumentException("Customs Fee cannot be negative");

//            customsFee = value;
//        }
//    }

//    public InternationalShipment(
//        string code,
//        string desc,
//        decimal weight,
//        decimal fee,
//        DeliveryAddress destination,
//        string country,
//        decimal customsFee)
//        : base(code, desc, weight, fee, destination)
//    {
//        DestinationCountry = country;
//        CustomsFee = customsFee;
//    }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + CustomsFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        Console.WriteLine("\nInternational Shipment");
//        base.PrintShipment();
//        Console.WriteLine("Destination Country: " + DestinationCountry);
//        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
//    }
//}


