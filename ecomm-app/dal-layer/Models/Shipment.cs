using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Shipment : BaseEntity
    {
        public Guid OrderId { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;

        public string Carrier { get; set; } = string.Empty;

        public DateTime? ShippedDate { get; set; }

        public DateTime? EstimatedDeliveryDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        public Order Order { get; set; } = new Order();
    }
}
