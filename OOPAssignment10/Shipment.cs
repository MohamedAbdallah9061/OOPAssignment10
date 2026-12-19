using System;

namespace OOPAssignment10
{
    public enum ShipmentStatus
    {
        Pending,
        InTransit,
        Delivered
    }
    public abstract partial class Shipment
    {
        #region Fields

        private string? description;
        private double weight;
        private double deliveryFee;
        private string? trackingCode;
        public ShipmentStatus TrackingStatus { get; set; }

        public static int TotalShipmentsCreated;

        protected DelliveryAddress Destination;

        #endregion

        #region Properties

        public string? TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public DelliveryAddress DestinationAddress
        {
            get { return Destination; }
            set
            {
                if (!value.Equals(Destination))
                    Destination = value;
            }
        }
        public string? Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value >= 0)
                    deliveryFee = value;
            }
        }

        public abstract double EstimatedCost { get; }

        #endregion

        #region Static Members

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        #endregion

        #region Constructors

        public Shipment()
        {
            TrackingCode = "Unknown";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
            TrackingStatus = ShipmentStatus.Pending;

            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;

            TrackingStatus = ShipmentStatus.Pending;

            TotalShipmentsCreated++;
        }

        public Shipment(
            string trackingCode,
            string description,
            double weight,
            double deliveryFee,
            DelliveryAddress address)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = address;
            TrackingStatus = ShipmentStatus.Pending;

            TotalShipmentsCreated++;
        }

        #endregion

        #region Methods

        public override string ToString()
        {
            return $"Description: {Description}, Weight: {Weight}, Delivery Fee: {DeliveryFee}";
        }

        public void updateDeliveryFee(double newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void updateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void updateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        public void updateAddress(string newAddress)
        {
            if (newAddress != null)
                Destination.City = newAddress;
        }
        public abstract void printShipmentDetails();

        public Shipment CopyShipment()
        {
            TotalShipmentsCreated++;
            return (Shipment)this.MemberwiseClone();
            
        }

        public Shipment ShallowCopy()
        {
            TotalShipmentsCreated++;
            return (Shipment)this.MemberwiseClone();
            
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            copy.Destination = new DelliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
            );
            TotalShipmentsCreated++;
            return copy;
        }

        // Partial method implementation
        public partial void OnTrackingStatusChanged(ShipmentStatus newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }   

        #endregion
    }
}