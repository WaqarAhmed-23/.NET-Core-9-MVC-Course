using Microsoft.AspNetCore.Mvc;

namespace MVC3_ConventionBasedRoutingWithEmpty.MyControllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
