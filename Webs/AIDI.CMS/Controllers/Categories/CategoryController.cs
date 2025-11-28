using Microsoft.AspNetCore.Mvc;

namespace AIDI.CMS.Controllers.Categories
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
