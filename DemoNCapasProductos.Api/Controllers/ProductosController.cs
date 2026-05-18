using Microsoft.AspNetCore.Mvc;

namespace DemoNCapasProductos.Api.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
