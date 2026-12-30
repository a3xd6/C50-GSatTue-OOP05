using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP05.Classes
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
               
            return $"{shipment.TrackingCode} | {shipment.GetType().Name.Replace("Shipment","")} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return String.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
