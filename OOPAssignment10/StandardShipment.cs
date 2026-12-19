using System;
using System.Collections.Generic;
using System.Text;
using static OOPAssignment10.Program;

namespace OOPAssignment10
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment() : base()
        {
        }
        public StandardShipment(string trackingCode) : base(trackingCode)

        {
        }
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }
        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public override void printShipmentDetails()
        {
            Console.WriteLine("Standard Shipment Details:"); 
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
        public string getTrackingStatus()
        {
            if (TrackingCode == "SH001")
                return "Shipment SH001 is Ready";
            else if (TrackingCode == "SH002")
                return "Shipment SH002 is Out for Delivery  ";
            else if (TrackingCode == "SH003")
                return "Shipment SH003 has been Delivered";
            else
                return $"Shipment {TrackingCode} status is Unknown";
        }
        public decimal CalculateInsurance()
        {
            return (decimal)(EstimatedCost * 0.5);
        }
    }
}
