using BtkAkademiAIBlog.WebApi.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BlogAIContext _context;

        public ProductsController(BlogAIContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ProductList()
        {
            var values = _context.Products.ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult AddProduct(Entities.Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok("Yeni ürün eklendi");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return Ok(new { message = $"{id} id'li ürün silindi." });
        }
        [HttpPut]
        public IActionResult UpdateProduct(Entities.Product product)
        {
            var existingProduct = _context.Products.Find(product.ProductId);
            if (existingProduct == null)
            {
                return NotFound();
            }
            existingProduct.ProductName = product.ProductName;
            existingProduct.ProductCategoryId = product.ProductCategoryId;
            existingProduct.ProductCategoryName = product.ProductCategoryName;
            existingProduct.ProductCategoryDescription = product.ProductCategoryDescription;
            existingProduct.ProductPrice = product.ProductPrice;
            existingProduct.ProductDescription = product.ProductDescription;
            existingProduct.ProductImageUrl = product.ProductImageUrl;
            _context.SaveChanges();
            return Ok("Ürün Güncelleme Başarılı");
        }
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
    }
}
