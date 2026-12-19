using System;

namespace OOPAssignment10
{

    public static  class ShipmentExtensions
    {
        // Extension Method 1   
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            string shipmentType = shipment.GetType().Name
                .Replace("Shipment", "");

            string status = shipment.TrackingStatus switch
            {
                ShipmentStatus.InTransit => "In Transit",
                ShipmentStatus.Delivered => "Delivered",
                _    => "Pending"
            };

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {status}";
        }

        // Extension Method 2
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            return shipment.TrackingStatus == ShipmentStatus.Delivered;
        }
    }
}