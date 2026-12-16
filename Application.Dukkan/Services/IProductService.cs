using Application.Dukkan.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dukkan.Services
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetProductsAsync();

        Task<ProductDto?> GetProductByIdAsync(int id);

        Task<ProductDto> CreateAsync(ProductCreateDto product);

        Task<bool> UpdateAsync(int id, ProductUpdateDto product);

        Task<bool> DeleteAsync(int id);
    }
}
