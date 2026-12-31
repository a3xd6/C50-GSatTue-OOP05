using C50_GSatTue_OOP05.Classes;
using C50_GSatTue_OOP05.Structs;

namespace C50_GSatTue_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region Q1 Object Copying

            // a] When you assign one object variable to another, the reference is copied, not the actual object.
            //    Both variables will refer to the same object in memory.
            // b] No, assigning one object variable to another does not create a new object.
            //    It only copies the reference of the existing object
            // c] Copying a Reference: Creates another variable that refers to the same object in memory.
            //    Copying an Object: Creates a new independent object with the same data as the original object.

            #endregion

            #region Q2 Shallow Copy vs Deep Copy

            // a] A Shallow Copy creates a new object and copies all field values from the original object.
            //    However, if a field contains a reference to another object,
            //    only the reference is copied, not the referenced object itself.
            // b] A Deep Copy creates a new object and copies all its fields,
            //    including the objects referenced by those fields.
            //    and the original object and the copied object are fully independent.
            // c] Reference type members are not copied. Only their references are copied,
            //    so both the original and copied objects refer to the same referenced objects.
            // d] Reference-type members are copied as new independent objects.
            //    Changes made to the referenced objects in the copied object do not affect the original object.
            // e] Deep Copy is safer when copying a Person object that contains an Address object.
            //    For example, if we want to modify the copied person's address without affecting the original person's address,
            //    Deep Copy ensures that both objects have independent Address objects

            #endregion

            #region Q3 Static Members

            // a] A static field belongs to the class itself and is shared among all objects of that class.
            //    An instance field belongs to a specific object, and each object has its own copy.
            // b] A static method belongs to the class rather than an object.
            //    It can be called using the class name without creating an object.
            //    No, static method cannot directly access instance members
            //    because instance members belong to specific objects.
            // c] A static constructor is used to initialize static members of a class.
            //    It is executed automatically once, before the class is first used.
            //    It cannot be called manually.
            // d] A static class is a class that cannot be instantiated.
            //    It can contain only static members and is used to group related utility methods and properties.
            //    No, you cannot create an object from a static class.

            #endregion

            #region Q4 Extension Methods

            // a] An Extension Method is a static method that allows us to add new functionality
            //    to an existing type without modifying its original source code or creating a new derived type.
            // b] The this keyword must be used before the first parameter.
            // c] An Extension Method must be declared inside a non-generic static class,
            //    and the extension method itself must be static.
            // d] No, an Extension Method cannot directly access private members.
            //    It can only access public members.

            #endregion

            #region Q5 Partial Classes and Partial Methods

            // a] A Partial Class is a class that can be split into multiple files.
            //    All parts are combined by the compiler into one class.
            // b] To organize the code, improve readability and maintainability,
            //    and allow multiple developers to work on different parts of the same class.
            // c] A Partial Method is a method that is declared in one part of a partial class
            //    and can be implemented in another part of the same class
            // d] If a traditional optional partial method has no implementation,
            //    the compiler removes its declaration and all calls to it. No error occur.

            #endregion



            #endregion


            #region Part 02 — Practical

            #region 1 Object Copying

            //Shipment expressShipment01 = new ExpressShipment("TR-21", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));

            //Shipment expressShipment02 = expressShipment01;
            //// expressShipment02 does not create a new object.
            //// It only copies the reference of expressShipment01.

            //Shipment expressShipment03 = expressShipment01.CopyShipment();
            //// CopyShipment() creates a new object with the same shipment data.

            //Console.WriteLine(expressShipment01.GetHashCode());
            //Console.WriteLine(expressShipment02.GetHashCode());
            //// expressShipment01 & expressShipment02 point to the same object in memory.
            //Console.WriteLine(expressShipment03.GetHashCode());
            //// expressShipment01 and expressShipment03 refer to two different objects in memory.


            #endregion

            #region 2 Shallow Copy

            //Shipment expressShipment01 = new ExpressShipment("TR-21", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));

            //Shipment expressShipment02 = expressShipment01.ShallowCopy();

            //// أنا غيرت الاستراكت لكلاس بتاع الديلفري ادرس
            //expressShipment02.Destination.City = "Giza";

            //expressShipment01.PrintShipment();
            //expressShipment02.PrintShipment();



            #endregion

            #region 3 Deep Copy

            //Shipment expressShipment01 = new ExpressShipment("TR-21", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));

            //Shipment expressShipment02 = expressShipment01.DeepCopy();

            //expressShipment01.PrintShipment();
            //expressShipment02.PrintShipment();

            //expressShipment02.Destination.City = "Giza";

            //expressShipment01.PrintShipment();
            //expressShipment02.PrintShipment();

            //Console.WriteLine(ReferenceEquals(expressShipment01.Destination,expressShipment02.Destination));

            #endregion

            #region 6 Static Method

            //Shipment expressShipment = new ExpressShipment("TR-20", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));
            //Shipment internationalShipment = new InternationalShipment("TR-21", "Laptop", 20, 10, 5, "Italy",
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));
            //Shipment standardShipment = new StandardShipment("TR-22", "Laptop", 20, 10,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));

            //Console.WriteLine($"Total Shipments Created : {Shipment.TotalShipmentsCreated}");

            #endregion

            #region 8 Extension Methods

            //Shipment shipment = new ExpressShipment("TR-20", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));

            //shipment.TrackingStatus = "In Transit";

            //Console.WriteLine(shipment.GetSummary());
            //Console.WriteLine(shipment.IsDelivered());

            //shipment.TrackingStatus = "Delivered";

            //Console.WriteLine(shipment.GetSummary());
            //Console.WriteLine(shipment.IsDelivered());

            #endregion

            #region 9 Partial Shipment Class & 10 Partial Method

            //Shipment shipment = new ExpressShipment("TR-20", "Laptop", 20, 10, 5,
            //    new DeliveryAddress("Cairo", "Eltahreer", 30));


            //shipment.UpdateTrackingStatus("Out For Delivery");

            //shipment.UpdateTrackingStatus("Delivered");

            #endregion

            #region 11 Main() Checklist

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();

            Shipment standardShipment = new StandardShipment(
                trackingCode: "SH001",
                description: "Laptop",
                weight: 3,
                deliveryFee: 10,
                destination: new DeliveryAddress("Cairo", "Tahrir", 10)
            );

            Shipment expressShipment = new ExpressShipment(
                trackingCode: "SH002",
                description: "Phone",
                weight: 2,
                deliveryFee: 15,
                extraFee: 5,
                destination: new DeliveryAddress("Alexandria", "Main", 20)
            );

            Shipment internationalShipment = new InternationalShipment(
                trackingCode: "SH003",
                description: "Camera",
                weight: 8,
                deliveryFee: 20,
                destinationCountry: "USA",
                customsFee: 10,
                destination: new DeliveryAddress("Cairo", "Nasr City", 30)
            );

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments....");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Standard Shipment Created\nExpress Shipment Created\nInternational Shipment Created\n\n");


            Console.WriteLine($"Total Shipments Created : {Shipment.TotalShipmentsCreated}\n\n");


            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment assignedShipment = standardShipment;

            Console.WriteLine($"\n\nOriginal Shipment : {standardShipment.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}\n\n");
            Console.WriteLine($"Same Object: {ReferenceEquals(standardShipment,assignedShipment)}\n\n");



            // ==========================================
            // Shallow Copy
            // ==========================================

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment shallowCopyShipment = expressShipment.ShallowCopy();

            Console.WriteLine($"\n\nOriginal Shipment Address : {expressShipment.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {shallowCopyShipment.Destination.City}\n\n");

            Console.WriteLine("Changing copied shipment address...\n\n");

            shallowCopyShipment.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {expressShipment.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {shallowCopyShipment.Destination.City}\n\n");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(expressShipment.Destination, shallowCopyShipment.Destination)}\n\n");



            // ==========================================
            // Deep Copy
            // ==========================================

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment deepCopyShipment = internationalShipment.DeepCopy();

            Console.WriteLine($"\n\nOriginal Shipment Address : {internationalShipment.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {deepCopyShipment.Destination.City}\n\n");

            Console.WriteLine("Changing copied shipment address...\n\n");

            deepCopyShipment.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {internationalShipment.Destination.City}");

            Console.WriteLine($"Copied Shipment Address : {deepCopyShipment.Destination.City}\n\n");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(internationalShipment.Destination, deepCopyShipment.Destination)}\n\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();

            standardShipment.TrackingStatus = "In Transit";
            expressShipment.TrackingStatus = "Out For Delivery";
            internationalShipment.TrackingStatus = "Delivered";

            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());

            Console.WriteLine($"{standardShipment.TrackingCode} is Delivered : {standardShipment.IsDelivered()}");
            Console.WriteLine($"{internationalShipment.TrackingCode} is Delivered : {internationalShipment.IsDelivered()}\n\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();

            standardShipment.UpdateTrackingStatus("Out For Delivery\n\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine($"\n\nTotal Shipments Created : {Shipment.TotalShipmentsCreated}\n\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();


            standardShipment.UpdateTrackingStatus("Delivered\n\n");


            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();

            #endregion

            #endregion
        }
    }
}
