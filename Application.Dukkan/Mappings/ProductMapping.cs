using Application.Dukkan.DTOs;
using Domain.Dukkan.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Text;
using static Application.Dukkan.DTOs.ProductDto;

namespace Application.Dukkan.Mappings
{
    public static class ProductMapping
    {
        public static ProductDto ToDto(this Product p) => new  ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.Category.Name);
    }
}
