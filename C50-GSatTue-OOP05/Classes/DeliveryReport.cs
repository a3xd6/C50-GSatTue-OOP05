using C50_GSatTue_OOP05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP05.Classes
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment?.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment?.CalculateInsurance():F2} EGP");
        }


    }
}
