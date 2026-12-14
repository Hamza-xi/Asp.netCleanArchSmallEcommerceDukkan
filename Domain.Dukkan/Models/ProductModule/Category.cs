using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.Models.ProductModule
{
    public class Category : BaseClass
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
