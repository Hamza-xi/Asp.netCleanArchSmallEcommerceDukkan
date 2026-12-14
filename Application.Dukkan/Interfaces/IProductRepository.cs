using Domain.Dukkan.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.Interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        void Update(Product product);
        void Delete(Product product);

        Task<int> SaveChangesAsync();
    }
}
