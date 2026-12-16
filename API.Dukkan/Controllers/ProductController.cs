using Application.Dukkan.DTOs;
using Application.Dukkan.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Dukkan.Controllers
{
    public class ProductController : Controller
    {
       private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<ActionResult<IReadOnlyList<ProductDto>>>GetProducts()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }
    }
}
