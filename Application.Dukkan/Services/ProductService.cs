using Application.Dukkan.DTOs;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;
using Domain.Dukkan.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.Services
{
    public class ProductService : IProductService
    {
        public readonly IProductRepository _product;

        public ProductService(IProductRepository product)
        {
            _product = product;
        }

        public async Task<IReadOnlyList<ProductDto>> GetProductsAsync()
        {
            var list = await _product.GetProductsAsync();
            return list.Select(i => i.ToDto()).ToList();
        }
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _product.GetProductByIdAsync(id);
            return product?.ToDto();
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto product)
        {
            var productEntity = new Product
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId
            };
            await _product.AddAsync(productEntity);
            await _product.SaveChangesAsync();
            var saved = await _product.GetProductByIdAsync(productEntity.Id);
            return saved.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDto Productdto)
        {
            var product = await _product.GetProductByIdAsync(id);
            if (product == null)
            {
                return false;
            }
            product.Name = Productdto.Name;
            product.Description = Productdto.Description;
            product.Price = Productdto.Price;
            product.StockQuantity = Productdto.StockQuantity;
            product.CategoryId = Productdto.CategoryId;
            await _product.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _product.GetProductByIdAsync(id);
            if (product == null)
            {
                return false;
            }
            _product.Delete(product);
            await _product.SaveChangesAsync();
            return true;
        }

 



   
    }
}
