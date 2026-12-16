
using Application.Dukkan.Interfaces;
using Domain.Dukkan.Models.ProductModule;
using Infrastructure.Dukkan.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Infrastructure.Dukkan.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbConext _context;

        public ProductRepository(ApplicationDbConext context)
        {
            _context = context;
        }

        // Get all products
       

        // Add product
        public async Task IProductRepository.AddAsync(Product product)
        
           => await _context.products.AddAsync(product);
        

        // Update product
        public void Update(Product product)
        
          =>  _context.products.Update(product);
        

        // Delete product
        public void Delete(Product product)
        
          =>  _context.products.Remove(product);
        

        // Save changes
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Product>> GetProductsAsync()
        {
            return await _context.products
               .Include(p => p.Category)
               .ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        Task<Product> IProductRepository.AddAsync(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
