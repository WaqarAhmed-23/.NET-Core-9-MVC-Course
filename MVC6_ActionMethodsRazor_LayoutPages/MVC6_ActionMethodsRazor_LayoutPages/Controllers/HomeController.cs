using Microsoft.AspNetCore.Mvc;
using MVC6_ActionMethodsRazor_LayoutPages.Models;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace MVC6_ActionMethodsRazor_LayoutPages.Controllers
{
    [Route("Home")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Attribute Routes for the root and index view:
        [HttpGet("~/")]
        [HttpGet("Index")]
        /* What is ActionResult?: ActionResult is a concrete class that implements IActionResult. When you want to return only ActionResult-based responses (like Ok(), NotFound(), BadRequest(), etc.) use ActionResult but not strongly typed data.
        */
        public ActionResult Index() => View();

        // Attribute Routes for the Privacy view with arguments:
        [HttpGet("Privacy/{id:int?}")]
        /* What is IActionResult?: IActionResult is an interface that represents the result of an action method. When your action might return different types of results (Ok, NotFound, BadRequest, FileResult, RedirectResult, etc.) use IActionResult;
           Use ActionResult<T>, for APIs lets you return either typed data or action results. It is a best choice for APIs (data + error handling + strong typing).
         */
        public IActionResult Privacy(int? id) => View();

        // Responds to "/Home/Error"
        [HttpGet("Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}
