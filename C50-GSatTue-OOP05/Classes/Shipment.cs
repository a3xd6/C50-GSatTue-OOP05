using C50_GSatTue_OOP05.Interfaces;
using C50_GSatTue_OOP05.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP05.Classes
{
    internal abstract partial class Shipment 
    {

        #region Fields

        private string trackingCode = "Unknown";
        private string description = "Unknown";
        private decimal weight;
        private decimal deliveryFee;
        public static int TotalShipmentsCreated;

        #endregion

        #region Properties

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        //public virtual decimal EstimatedCost
        //{
        //    get => DeliveryFee + (Weight * 5);
        //}

        public abstract decimal EstimatedCost { get; }

 
        #endregion

        #region Constructor

        static Shipment()
        {
            Console.WriteLine("\n\nShipment System Initialized\n\n");
            TotalShipmentsCreated = 0;
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;
            Destination = new DeliveryAddress("Default", "Default Street", 0);
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        #endregion

        #region Methods

        public decimal UpdateDeliveryFee(decimal newFee)
        {
            return this.DeliveryFee = newFee;
        }

        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine("===== Shipment Information =====");

        //    Console.WriteLine($"Tracking Code: {TrackingCode}");
        //    Console.WriteLine($"Description: {Description}");
        //    Console.WriteLine($"Weight: {Weight}");
        //    Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        //    Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        //    Console.WriteLine($"Estimated Cost: {EstimatedCost}");

        //    Console.WriteLine("================================");
        //}

        public abstract void PrintShipment();

        public void WeightUpdate(decimal newWeight)
        {
            if (newWeight >= 0)
                Weight = newWeight;
        }
        public void WeightUpdate(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }


        public Shipment CopyShipment()
        {
            return (Shipment) MemberwiseClone();
        }


        public Shipment ShallowCopy()
        {
            return (Shipment) MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment) MemberwiseClone();
            copy.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return copy;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }


        partial void OnTrackingStatusChanged(string newStatus)
        {
            this.TrackingStatus= newStatus;
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        #endregion


    }
}

