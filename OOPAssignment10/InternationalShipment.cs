using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment10
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customFee;
        public string DestinationCountry
        {
            get
            {

                return destinationCountry;
            }
            set
            {
                if (string.IsNullOrEmpty(destinationCountry))
                {
                    destinationCountry = value;
                }

            }
        }

        public decimal CustomFee
        {
            get
            {

                return customFee;

            }
            set
            {
                if (customFee >= 0)
                    customFee = value;
            }
        }
        public InternationalShipment() : base()
        {
            this.customFee = 0;
            this.destinationCountry = "Unknown";
        }
        public InternationalShipment(string trackingCode, string destinationCountry) : base(trackingCode)
        {
            this.destinationCountry = destinationCountry;
        }
        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address, string destinationCountry, decimal customFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.destinationCountry = destinationCountry;
            this.customFee = customFee;
        }
        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + (double)customFee; }
        }
        public override void printShipmentDetails()
        {
            Console.WriteLine("International Shipment Details:");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Custom Fee: {CustomFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Generating customs report for shipment {TrackingCode} to {DestinationCountry} with custom fee {CustomFee}");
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
            return (decimal)(EstimatedCost * 0.12);
        }

    }
}
