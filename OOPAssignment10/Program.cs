using System.Drawing;
using System.Net;

namespace OOPAssignment10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //a
            //you copy the reference, not the actual object.
            //This means both variables point to the same object in memory
            ///////////////////////////////////
            //b
            //No. Assigning one object variable to another does NOT create a new object.
            //It copies the reference (memory address) of the existing object.
            //////////////////////////
            //c
            //Copying a reference: Two variables point to the same object.
            //Copying an object: Creates a separate object with its own data.


            #endregion
            #region q2
            //a
            //A Shallow Copy creates a new object and copies the values of the original object's fields into it.
            //However, if the original object contains references to other objects,
            //those references are copied too, meaning both objects share the same nested objects.
            /////////////////////////////
            //b
            //Deep Copy creates a completely independent copy of an object, including its nested objects.
            //c 
            //if the original object contains references to other objects,
            //those references are copied too, meaning both objects share the same nested objects.
            /////////////////////////////
            ///
            //d Deep Copy creates a completely independent copy of an object, including its nested objects.
            //e
            //
            // Create an independent copy
            //Employee e1 = new Employee("Ali", new Address("Cairo"));
            //Employee e2 = e1.DeepCopy();

            // Modify the copied employee
            //e2.Name = "Ahmed";
            //e2.Address.City = "Alexandria";

            // Print original employee
            //Console.WriteLine("Original Employee:");
            //Console.WriteLine(e1.Name); //Ali
            //Console.WriteLine(e1.Address.City);//Cairo

            // Print copied employee
            //  Console.WriteLine("\nCopied Employee:");
            //Console.WriteLine(e2.Name);//Ahmed
            //Console.WriteLine(e2.Address.City);//Alexandria

            #endregion
            #region q3
            //a , a static field belongs to the class itself,
            //while an instance field belongs to each individual object created from that class
            //b 
            //A static method is a method that belongs to the class itself, not to a specific object.
            //You can call it using the class name without creating an object.
            //c
            //static constructor is a special constructor used to initialize static fields or static data in a class.
            //The static constructor executes automatically once,
            //before the class is first used, when the runtime initializes the class
            //d
            //A static class in C# is a class that cannot be instantiated.
            //It contains only static members, such as static fields, properties, and methods.

            #endregion

            #region q4
            //a special method that allows you to add new functionality to an existing class
            //b this keyword
            //c
            //Extension Method must be declared inside a static class.
            //d
            //Extension methods cannot directly access private members because they are defined outside the class.

            #endregion

            #region q5
            //a 
            //class that is divided into two or more separate files.
            //All parts are combined by the compiler into one single class when the program is compiled.
            //b
            //to make large projects easier to organize, maintain, and develop.
            //c
            //a method declared inside a partial class,
            //where its declaration and implementation can be written in different parts of the same class.
            //d
            //the compiler removes the method declaration and all calls to it during compilation.
            #endregion


            #region Practical

            DelliveryAddress address = new DelliveryAddress("New York", "5th Avenue", 123);

            // Create the first shipment object
            StandardShipment shipment1 = new StandardShipment(
                "SH001",
                "Electronics",
                3,
                50,
                address
            );

            // Assign shipment1 reference to shipment2
            Shipment shipment2 = shipment1;

            // Check if both variables reference the same object
            Console.WriteLine(ReferenceEquals(shipment1, shipment2));

            // Modify using shipment2
            shipment2.UpdateTrackingStatus(ShipmentStatus.InTransit);

            // Read using shipment1
            Console.WriteLine(shipment1.TrackingStatus);

            // Create a shallow copy
            Shipment shallowCopy = shipment1.ShallowCopy();

            // Check if both shipments share the same address
            Console.WriteLine(
                ReferenceEquals(
                    shipment1.DestinationAddress,
                    shallowCopy.DestinationAddress
                )
            );

            shallowCopy.updateAddress("Alexandria");

            Console.WriteLine(shipment1.DestinationAddress.City);
            Console.WriteLine(shallowCopy.DestinationAddress.City);

            Shipment DeepCopy = shipment1.DeepCopy();

            // Check if both shipments share the same address
            Console.WriteLine(
                ReferenceEquals(
                    shipment1.DestinationAddress,
                    DeepCopy.DestinationAddress
                )
            );

            DeepCopy.updateAddress("Aswan");

            Console.WriteLine(shipment1.DestinationAddress.City);
            Console.WriteLine(DeepCopy.DestinationAddress.City);
            Console.WriteLine(Shipment.TotalShipmentsCreated);
            DeliveryUtilities.PrintSeparator();
           Console.WriteLine(shipment1.GetSummary());
            shipment1.UpdateTrackingStatus(ShipmentStatus.Delivered);
            Console.WriteLine(shipment1.IsDelivered());
            Console.WriteLine(shipment1.GetSummary());








            #endregion
        }
    }
}
