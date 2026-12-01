using System;
using System.Collections.Generic;
using System.Text;

namespace AssigmentOOP1
{
    internal class Shipment
    {
        //public string Description;
        //public double Weight;
        //public decimal DeliveryFee;

        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public string TrackingCode { get { return trackingCode; } }
        public string Description
        {
            get { return description; }
            set { if (!string.IsNullOrWhiteSpace(value)) description = value; }
        }
        public double Weight
        {
            get { return weight; }
            set { if (value > 0) weight = value; }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set { if (value >= 0) deliveryFee = value; }
        }
        public DeliveryAddress Destination { get; set; }
        public decimal EstimatedCost { get { return DeliveryFee + ((decimal)Weight * 5); } }

    }
}
