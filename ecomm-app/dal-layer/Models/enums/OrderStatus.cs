using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models.enums
{
    public enum OrderStatus

    {

        Processing,

        Undeliverable,

        Pending,

        Cancelled,

        AvailableForPickup,

        PickedUp,

        OutForDelivery,

        Delivered

    }

}
