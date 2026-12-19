using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment10
{
    public static class DeliveryHelper
    {
       public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.printShipmentDetails();
            }
       }
    }
}
