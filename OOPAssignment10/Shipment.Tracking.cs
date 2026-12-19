namespace OOPAssignment10
{
    public abstract partial class Shipment
    {
     

      
  

        // Partial method declaration
        public partial void OnTrackingStatusChanged(ShipmentStatus newStatus);

        public void UpdateTrackingStatus(ShipmentStatus newStatus)
        {
            if (!TrackingStatus.Equals(newStatus))
            {
                TrackingStatus = newStatus;

                // Call partial method
                OnTrackingStatusChanged(newStatus);
            }
        }
    }
}