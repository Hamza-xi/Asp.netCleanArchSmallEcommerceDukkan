using Domain.Dukkan.Models.PaymentModule;
using Domain.Dukkan.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Dukkan.Models.OrderModule
{
    public class Order : BaseClass
    {
        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; }

        public decimal TotalAmount { get; set; }

        [ForeignKey("CustomerId")]
        public Customer customer { get; set; }
        public int CustomerId { get; set; }

        public Payment Payment { get; set; }
        
        public ICollection<OrderItems> OrderItems { get; set; } = new HashSet<OrderItems>();

        
    }
}
