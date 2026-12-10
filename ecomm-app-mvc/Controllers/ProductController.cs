using Microsoft.AspNetCore.Mvc;

namespace ecomm_app_mvc.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            return View();
        }
    }
}
