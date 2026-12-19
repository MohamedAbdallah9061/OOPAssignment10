using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment10
{
    public sealed class CompletedShipment:Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public override void printShipmentDetails()
        {
            Console.WriteLine("Completed Shipment Details:");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
    }
}
