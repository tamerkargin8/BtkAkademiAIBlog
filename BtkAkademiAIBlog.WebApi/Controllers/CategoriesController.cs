using BtkAkademiAIBlog.WebApi.Context;
using BtkAkademiAIBlog.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly BlogAIContext _context;

        public CategoriesController(BlogAIContext context)
        {
            _context = context;
        }
        //Crud işlemleri için gerekli action methodları buraya yazılacak

        [HttpGet] // Listeleme işlemi için GET isteği
        public IActionResult CategoryList()
        {
            var values = _context.Categories.ToList();
            return Ok(values);
        }
        [HttpPost] // Ekleme işlemi için POST isteği
        public IActionResult AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok("Yeni kategori eklendi");
        }
        [HttpDelete("{id}")] // Silme işlemi için DELETE isteği
        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return Ok(new { message = $"{id} id'li kategori silindi." });
        }

        [HttpPut] // Güncelleme işlemi için PUT isteği
        public IActionResult UpdateCategory(Category category)
        {
            var existingCategory = _context.Categories.Find(category.CategoryId);
            if (existingCategory == null)
            {
                return NotFound();
            }
            existingCategory.CategoryName = category.CategoryName;
            _context.SaveChanges();
            return Ok(" Kategori Güncelleme Başarılı");
        }

        [HttpGet("{id}")] // ID'ye göre kategori getirme işlemi için GET isteği - HttpGet("{id}") ile id parametresi alır yoksa çalışmaz
        public IActionResult GetCategoryById(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
    }
}
