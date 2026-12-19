using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment10
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + (double)ExtraFee; }
        }

        public ExpressShipment() : base()
        {
            this.ExtraFee = 0;

        }
        public ExpressShipment(string trackingCode, decimal extraFee) : base(trackingCode)
        {
            this.extraFee = extraFee;
        }
        public ExpressShipment(decimal extraFee, string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.extraFee = extraFee;
        }
        public override void printShipmentDetails()
        {
            Console.WriteLine("Express Shipment Details:");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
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
            return (decimal)(EstimatedCost * 0.8);
        }       
    }
}
