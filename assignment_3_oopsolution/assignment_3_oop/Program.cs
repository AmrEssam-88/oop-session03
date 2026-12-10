/*
======================================================================================
Part 01 — Theoretical Questions
======================================================================================
Q1 Overloading, Overriding, and Binding
----------------------------------------
a) What is the difference between Method Overloading and Method Overriding?
الاجابة:هي 
                              ----
- Method Overloading:one person_many tasks same name,different parameters
إنك تعمل أكتر من ميثود بنفس الاسم جوه نفس الكلاس بس بـ
parameters
مختلفة والـ
compiler
بيختار الأنسب وقت الـ
compile time
حسب الحاجات اللي بعتها
                        ----
- Method Overriding:Many people — same task, different style
كلاس ابن يغير ميثود كانت
virtual
او
abstract
في الاب باستخدام
override
بنفس الاسم وال
 parameters
والقرار بيتاخد وقت الـ
run time
                      ---------------
b) What is the difference between Static Binding and Dynamic Binding?
الاجابة :هي
                                    ----
-Static Binding:Early Binding
بيتم تحديده وقت الـ
compile time 
عن طريق
الـ compiler
Faster ->the target address is fixed before the program runs
The reference type decides
Used with:
Method Overloading
Method Hiding
Non-virtual methods
Static methods
                                 ----
-Dynamic Binding:Late Binding
بيتم تحديده وقت الـ
run time
عن طريق
CLR
Slightly slower —> a lookup per call
The actual object in memory decides
Used with:
Method Overriding
Abstract methods
Interface methods
---------------------------------------------------
Q2: Sealed Classes and Methods
------------------------------
a) What is the purpose of the sealed keyword when applied to a class?
                                   ____
الاجابة:هي 

-Protect Logic:Prevents unsafe overrides
No one can change how your class behaves through inheritance

-Performance:The runtime knows the class can never be extended
so the JIT can often skip the virtual lookup and call the method directly

-Design Intent:بيوضح ان الكلاس ده مش معمول عشان يتوسع او يتورث منه
                             _________________
b) What is the difference between a sealed class and a sealed method?
الاجابة :هي 

-Sealed Class:بيمنع الوراثة من الكلاس كله مفيش اي كلاس يقدر يورث منه
                                
-Sealed Method: بتيجي دايما مع
sealed override
داخل 
derived class 
عشان تقفل الـ
overriding
للميثود دي بس في الكلاسات اللي تحتها لكن الكلاس نفسه لسه ينفع يتورث منه عادي
                                 _______________
c) Can a sealed method be overridden? Why?
NO
الـ
compiler
بيطلع
error CS0239
 ------------------- Why?
لان
sealed
مع
override
بتنقفل الـ
override
 للميثود دي عند المستوى ده وبتمنع اي كلاس فرعي تحتها يعمل لها
override
 تاني في سلسلة الوراثة

*/
/*
==============================================================================
Part 02 — Practical
==============================================================================
 */

using System;
namespace assignment_3_oop
{
    public class DeliveryAddress
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public double DeliveryFee { get; set; }
        public DeliveryAddress Address { get; }

        public Shipment(string trackingCode, string description, double weight, double deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress();
        }

        public virtual double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee, double extraFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }

        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public double CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, string destinationCountry, double customsFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs report generated.");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, double deliveryFee, string destinationCountry, double customsFee)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority customs report generated.");
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class DeliveryCenter
    {
        public Driver? Driver { get; set; }

        private Shipment[] Shipments = new Shipment[10];
        private int count = 0;

        public void AddShipment(Shipment shipment)
        {
            Shipments[count++] = shipment;
        }

        public void RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (Shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        Shipments[j] = Shipments[j + 1];
                    Shipments[--count] = null!;
                    return;
                }
            }
        }

        public Shipment this[int index]
        {
            get { return Shipments[index]; }
            set { Shipments[index] = value; }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                    if (Shipments[i].TrackingCode == trackingCode)
                        return Shipments[i];
                return null;
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Driver : {Driver?.FullName}");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
                Shipments[i].PrintShipment();
            }

            Console.WriteLine();
            Console.WriteLine("========================================");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    class Program
    {
        static void Silent(Action action)
        {
            TextWriter original = Console.Out;
            Console.SetOut(TextWriter.Null);
            action();
            Console.SetOut(original);
        }

        static void Main()
        {
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter();
            center.Driver = driver;

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            Silent(() => DeliveryHelper.PrintShipmentDetails(standard));
            Console.WriteLine("Standard Shipment Printed Successfully.");
            Console.WriteLine();
            Silent(() => DeliveryHelper.PrintShipmentDetails(express));
            Console.WriteLine("Express Shipment Printed Successfully.");
            Console.WriteLine();
            Silent(() => DeliveryHelper.PrintShipmentDetails(international));
            Console.WriteLine("International Shipment Printed Successfully.");
            Console.WriteLine();
            Console.WriteLine("========================================");

            Console.WriteLine();
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine();
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5);
            Console.WriteLine();
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();
            Console.WriteLine("========================================");

            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] shipments = { standard, express, international };
            string[] names = { "Standard", "Express", "International" };
            int k = 0;
            foreach (Shipment sh in shipments)
            {
                Console.WriteLine();
                Silent(() => sh.PrintShipment());
                Console.WriteLine($"{names[k++]} Shipment...");
            }
            Console.WriteLine();
            Console.WriteLine("========================================");

            // class Test : CompletedShipment { }  -> error, CompletedShipment is sealed
            // class Test : PriorityInternationalShipment { public override void GenerateCustomsReport() { } }  -> error, method is sealed
        }
    }
}
