using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.Models.OrderModule.OrderEnums
{
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
}
