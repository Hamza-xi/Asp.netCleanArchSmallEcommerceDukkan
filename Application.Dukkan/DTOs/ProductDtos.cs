using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Application.Dukkan.DTOs
{

        public record ProductDto(
            int Id, string Name, string? Description, decimal Price, int StockQuantity, string CategoryName);
   
        public record ProductCreateDto(
            string Name, string? Description, decimal Price, int StockQuantity, int CategoryId);

        public record ProductUpdateDto(
         string Name, string? Description, decimal Price, int StockQuantity, int CategoryId);

    
}
