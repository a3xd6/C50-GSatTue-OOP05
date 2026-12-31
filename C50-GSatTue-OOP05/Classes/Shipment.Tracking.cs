using C50_GSatTue_OOP05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP05.Classes
{
    internal partial class Shipment : ITrackable
    {
        public string TrackingStatus { get; set; } = "Unkonwn";

        public string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        public void UpdateTrackingStatus(string trackingStatus)
        {
            OnTrackingStatusChanged(trackingStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
