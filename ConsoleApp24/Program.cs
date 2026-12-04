#region Question 1
//a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//A struct is a value type when we copy it to another variable a separate copy is created modifying the copy does not affect the original variable
#endregion
#region Question 2
//b)  What happens when a Customer variable is copied into another variable and one variable modifies the object 
//A class is a reference type when we copy a class variable both variables refer to the same object in memory modifying the object through one variable will affect what we see through the other variable
#endregion
#region Question 3
//a) a) Identify at least three problems with this design from an encapsulation perspective.
//All fields are public so they can be accessed and modified directly
//    There is no validation so Weight and deliveryFee can have negative values
//    There is no control over how the data is changed which can lead to incorrect values
#endregion
#region Question 4
//(b) How can private fields and public properties improve this design?
//Private fields protect the data from direct access public properties allow controlled access using get and set they can also validate values before assigning them
#endregion
#region Question 5
// Create a DeliveryAddress struct with: 
//• City of type string. 
//• Street of type string. 
//• BuildingNumber of type int. 
//• A constructor that initializes all fields. 
//• A GetFullAddress() method that returns the complete address as one string. 
//Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that 
//the original did not change.

//using System;

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int buildingNumber)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = buildingNumber;
//    }

//    public string GetFullAddress()
//    {
//        return City + ", " + Street + ", Building " + BuildingNumber;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 10);

//        DeliveryAddress address2 = address1;

//        address2.City = "Alexandria";

//        Console.WriteLine(address1.GetFullAddress());
//        Console.WriteLine(address2.GetFullAddress());
//    }
//}

#endregion
#region Question 6
//.Ceate a Shipment struct The struct should contain the following private fields: 
//● TrackingCode
//● Description 
//● Weight 
//● DeliveryFee 
//It should also contain a public property: Destination(DeliveryAddress) Apply proper encapsulation using public properties with the following validation rules:TrackingCode cannot be null, empty, or whitespace.Description cannot be null, empty, or whitespace. Weight must be greater than 0. DeliveryFee must be greater than 0If an invalid value is assigned, keep the previous valid value.
//Add the following properties: TrackingCode: read - only from outside the struct.Description: read / write property with validation Weight: read / write property with validation.DeliveryFee: public getter and private setter.Destination: public read/ write property.EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5) The EstimatedCost value must be calculated when requested and must not be stored in a separate field 

//using System;

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int buildingNumber)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = buildingNumber;
//    }

//    public string GetFullAddress()
//    {
//        return City + ", " + Street + ", Building " + BuildingNumber;
//    }
//}

//public struct Shipment
//{
//    private string trackingCode;
//    private string description;
//    private double weight;
//    private decimal deliveryFee;

//    public string TrackingCode
//    {
//        get { return trackingCode; }
//    }

//    public string Description
//    {
//        get { return description; }
//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//            {
//                description = value;
//            }
//        }
//    }

//    public double Weight
//    {
//        get { return weight; }
//        set
//        {
//            if (value > 0)
//            {
//                weight = value;
//            }
//        }
//    }

//    public decimal DeliveryFee
//    {
//        get { return deliveryFee; }
//        private set
//        {
//            if (value > 0)
//            {
//                deliveryFee = value;
//            }
//        }
//    }

//    public DeliveryAddress Destination { get; set; }

//    public decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + ((decimal)Weight * 5);
//        }
//    }

//    public Shipment(string code, string desc, double w, decimal fee, DeliveryAddress address)
//    {
//        if (string.IsNullOrWhiteSpace(code) ||
//            string.IsNullOrWhiteSpace(desc) ||
//            w <= 0 || fee <= 0)
//        {
//            throw new ArgumentException("Invalid shipment data");
//        }

//        trackingCode = code;
//        description = desc;
//        weight = w;
//        deliveryFee = fee;
//        Destination = address;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 10);

//        Shipment shipment1 = new Shipment("TR001", "Books", 2, 40m, address);

//        Console.WriteLine(shipment1.TrackingCode);
//        Console.WriteLine(shipment1.Description);
//        Console.WriteLine(shipment1.Weight);
//        Console.WriteLine(shipment1.DeliveryFee);
//        Console.WriteLine(shipment1.Destination.GetFullAddress());
//        Console.WriteLine(shipment1.EstimatedCost);

//        shipment1.Weight = -5;
//        Console.WriteLine(shipment1.Weight);
//    }
//}

#endregion
#region Question 7
//Add constructor overloading to Shipment: 
//• The first constructor receives only trackingCode. 
//• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
//default destination. 
//• The second constructor receives trackingCode, description, weight, deliveryFee, and destination. 
//• Each constructor must initialize the object with valid data. 

//using System;

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;
//}

//public struct Shipment
//{
//    private string trackingCode;
//    private string description;
//    private double weight;
//    private decimal deliveryFee;

//    public DeliveryAddress Destination { get; set; }

//    public Shipment(string trackingCode)
//    {
//        if (string.IsNullOrWhiteSpace(trackingCode))
//        {
//            throw new ArgumentException("Invalid tracking code");
//        }

//        this.trackingCode = trackingCode;
//        description = "Unknown";
//        weight = 1;
//        deliveryFee = 50m;
//        Destination = new DeliveryAddress();
//    }

//    public Shipment(string trackingCode, string description,
//                    double weight, decimal deliveryFee,
//                    DeliveryAddress destination)
//    {
//        if (string.IsNullOrWhiteSpace(trackingCode) ||
//            string.IsNullOrWhiteSpace(description) ||
//            weight <= 0 || double.IsNaN(weight) ||
//            deliveryFee <= 0)
//        {
//            throw new ArgumentException("Invalid shipment data");
//        }

//        this.trackingCode = trackingCode;
//        this.description = description;
//        this.weight = weight;
//        this.deliveryFee = deliveryFee;
//        Destination = destination;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Shipment shipment1 = new Shipment("TR001");

//        DeliveryAddress address = new DeliveryAddress();
//        address.City = "Cairo";
//        address.Street = "Tahrir";
//        address.BuildingNumber = 10;

//        Shipment shipment2 = new Shipment("TR002", "Books", 2, 40m, address);

//        Console.WriteLine("Shipments created successfully");
//    }
//}

#endregion
#region  question 8
//. Add the following methods to Shipment: 
//• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0. 
//• PrintShipment(): prints all shipment information, including the estimated cost

//using System;

//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;
//}

//public struct Shipment
//{
//    public string TrackingCode { get; set; }
//    public string Description { get; set; }
//    public double Weight { get; set; }
//    public decimal DeliveryFee { get; private set; }
//    public DeliveryAddress Destination { get; set; }

//    public decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (decimal)Weight * 5;
//        }
//    }

//    public Shipment(string code, string description,
//                    double weight, decimal fee,
//                    DeliveryAddress destination)
//    {
//        TrackingCode = code;
//        Description = description;
//        Weight = weight;
//        DeliveryFee = fee;
//        Destination = destination;
//    }

//    public void UpdateDeliveryFee(decimal newFee)
//    {
//        if (newFee > 0)
//        {
//            DeliveryFee = newFee;
//        }
//    }

//    public void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//        Console.WriteLine("Weight: " + Weight);
//        Console.WriteLine("Delivery Fee: " + DeliveryFee);
//        Console.WriteLine("City: " + Destination.City);
//        Console.WriteLine("Street: " + Destination.Street);
//        Console.WriteLine("Building Number: " + Destination.BuildingNumber);
//        Console.WriteLine("Estimated Cost: " + EstimatedCost);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address = new DeliveryAddress();

//        address.City = "Cairo";
//        address.Street = "Tahrir";
//        address.BuildingNumber = 10;

//        Shipment shipment = new Shipment("TR001", "Books", 2, 50m, address);

//        shipment.UpdateDeliveryFee(60m);

//        shipment.PrintShipment();
//    }
//}

#endregion
#region     question 9
//Add Method named AddShipment:  ● Adds the shipment to the first available position. ● Returns true if the shipment was added successfully. ● Returns false if the delivery center is full 

using System;

public struct Shipment
{
    public string TrackingCode;
}

public struct DeliveryCenter
{
    private Shipment[] shipments;
    private int count;

    public DeliveryCenter()
    {
        shipments = new Shipment[10];
        count = 0;
    }

    public bool AddShipment(Shipment shipment)
    {
        if (count < 10)
        {
            shipments[count] = shipment;
            count++;

            return true;
        }
        else
        {
            return false;
        }
    }
}

class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        Shipment shipment1 = new Shipment();
        shipment1.TrackingCode = "TR001";

        bool result = center.AddShipment(shipment1);

        Console.WriteLine(result);
    }
}

#endregion