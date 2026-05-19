using Microsoft.AspNetCore.Mvc;

namespace mvc.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult SearchProduct()
        {
            return View();
        }
    }
}
