using Domain.Dukkan.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Dukkan.Models.PaymentModule
{
    public class Payment : BaseClass
    {
        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; }

        public DateTime PaidAt { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        public int OrderId { get; set; }
    }
}
