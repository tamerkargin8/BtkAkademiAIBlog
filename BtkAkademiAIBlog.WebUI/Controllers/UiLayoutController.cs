using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebUI.Controllers
{
    public class UiLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
