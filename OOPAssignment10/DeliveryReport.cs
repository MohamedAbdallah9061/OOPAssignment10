using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment10
{
    internal class DeliveryReport
    {
       public void printShipment(ITrackable Shipment)
        {
               Console.WriteLine("Delivery Report: ");
               Console.WriteLine(Shipment.getTrackingStatus());
        }

        public void printInsurance(IInsurable Shipment)
        {
            Console.WriteLine("Insurance Report: ");
            Console.WriteLine($"Insurance Cost: {Shipment.CalculateInsurance()}");
        }
    }
}
