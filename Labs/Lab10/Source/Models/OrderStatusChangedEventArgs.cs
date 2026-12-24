using System;

namespace AutoServiceApp
{
    public sealed class OrderStatusChangedEventArgs : EventArgs
    {
        public string VehicleInfo { get; }
        public string OldStatus { get; }
        public string NewStatus { get; }

        public OrderStatusChangedEventArgs(string vehicleInfo, string oldStatus, string newStatus)
        {
            VehicleInfo = vehicleInfo;
            OldStatus = oldStatus;
            NewStatus = newStatus;
        }
    }
}