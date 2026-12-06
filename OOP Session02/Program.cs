#region Quistion 1
//Question 1 Answer the following questions: 
//a) What is the difference between a class and a struct?
//b) Why are classes more suitable than structs for large applications? 

//a)1. Class : هو نوع بيانات يستخدم لإنشاء Objects، ويعتبر Reference Type، أي أن المتغير يخزن مرجعاً للكائن وليس نسخة مستقلة منه
//2.Struct : هو نوع بيانات يستخدم لتجميع البيانات، ويعتبر Value Type، أي أن المتغير يحتوي على القيمة نفسها


//b) لأن ال Classes:
//1.تدعم الوراثة(Inheritance)، مما يسمح بإعادة استخدام الكود.
//2. تدعم تعدد الأشكال (Polymorphism).
//3. تدعم التغليف (Encapsulation) لحماية البيانات.
//4. تجعل تنظيم وتطوير وصيانة البرامج الكبيرة أسهل.
#endregion

#region Quistion 2
//Consider the following code:

//a) class shipment is the parent class
//b) class expressShipment is the child class 
//c) Tracking Code
//d) الوراثة أفضل من تكرار نفس الكود في أكثر من Class لأنها:
//1. Code Reusability: إعادة استخدام الكود بدلاً من كتابته أكثر من مرة.
//2. Less Code Duplication: تقليل تكرار الأكواد.
//3. Easy Maintenance: تسهيل تعديل وصيانة البرنامج.
//4. Extensibility: إمكانية إضافة وظائف جديدة في الـ Child Class.


#endregion

#region Quistion 3
//Part 2
using System;

struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty");

        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty");

        if (buildingNumber <= 0)
            throw new ArgumentException("Building Number must be greater than 0");

        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return City + ", " + Street + ", Building " + BuildingNumber;
    }
}

class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;

    public string TrackingCode
    {
        get { return trackingCode; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking Code cannot be empty");

            trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty");

            description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than 0");

            weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Delivery Fee must be greater than 0");

            deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }


    public virtual decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }


    public Shipment()
    {
    }

    
    public Shipment(string trackingCode, string description,
                    decimal weight, decimal deliveryFee,
                    DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    
    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

   
    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}


class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("ExtraFee must be greater than or equal to 0");

            extraFee = value;
        }
    }
    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

  
    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }
}


class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Destination Country cannot be empty");

            destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Customs Fee must be greater than or equal to 0");

            customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee
    ) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }
}


class DeliveryCenter
{
    public string CenterName { get; set; }

    private Shipment[] shipments = new Shipment[20];

    private int count = 0;

    public DeliveryCenter(string centerName)
    {
        if (string.IsNullOrWhiteSpace(centerName))
            throw new ArgumentException("Invalid Center Name");

        CenterName = centerName;
    }

  
    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            return shipments[index];
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        if (count >= 20)
        {
            Console.WriteLine("Delivery Center is Full");
            return false;
        }

        if (this[shipment.TrackingCode] != null)
        {
            Console.WriteLine("Shipment Already Exists");
            return false;
        }

        shipments[count] = shipment;
        count++;

        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;

                return true;
            }
        }

        return false;
    }

    public Shipment SearchShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
                return shipments[i];
        }

        return null;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("Center Name: " + CenterName);

        if (count == 0)
        {
            Console.WriteLine("No Shipments Found");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("\nShipment Number: " + (i + 1));

            shipments[i].PrintShipment();
        }
    }
}


#endregion