using Microsoft.AspNetCore.Mvc;

namespace MVC3_ConventionBasedRoutingWithEmpty.MyControllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
        
        public int Details(int id) // The ID parameter to get the url request id; 
        {
            return id;
        }
    }
}
