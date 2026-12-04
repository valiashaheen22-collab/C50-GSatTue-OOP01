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

using System;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return City + ", " + Street + ", Building " + BuildingNumber;
    }
}

class Program
{
    static void Main()
    {
        DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 10);

        DeliveryAddress address2 = address1;

        address2.City = "Alexandria";

        Console.WriteLine(address1.GetFullAddress());
        Console.WriteLine(address2.GetFullAddress());
    }
}

#endregion
