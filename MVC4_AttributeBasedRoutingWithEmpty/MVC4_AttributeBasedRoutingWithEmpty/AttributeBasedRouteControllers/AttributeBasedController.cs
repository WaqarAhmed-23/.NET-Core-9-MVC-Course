using Microsoft.AspNetCore.Mvc;

namespace MVC4_AttributeBasedRoutingWithEmpty.AttributeBasedRouteControllers
{
    // ******** Attribute Based Routing in .NET Core Empty application ********

    // Note: The Route can be applied on Controllers as well;
    //[Route("AttributeBased")]
    //[Route("[controller]")] // This means that the controller’s base URL will be "Controller", it is also called token for the URL;
    [Route("[controller]/[action]")] // More shorthand token route;
    public class AttributeBasedController : Controller
    {
        // Route Attribute/Data Annotation:
        //[Route("AttributeBased")]
         //[Route("AttributeBased/Index")]

        // Note: As we know that we can add route to the controller directly, So, there is no need to add Controller name in route again & again!;
        [Route("")] // This may be work :(;
        [Route("~/")] // Use this route for the root or empty url;
        [Route("~/AttributeBased")] // Root action method;
        //[Route("Index")] // This will work as well by just putting the method name to call it using attribute based routing!;
        public IActionResult Data()
        {
            return View("~/Views/AttributeBased/Index.cshtml"); // Return view using the path;
        }

        //public IActionResult Index()
        //{
        //    return View(); // This is Scaffolded View of Index method!;
        //}

        //[Route("AttributeBased/About")] // Route for About page;
        //[Route("About")]
        //[Route("[action]")] // Shorthand token route for About Page;
        public IActionResult About()
        {
            return View();
        }

        //[Route("AttributeBased/Details/{id?}")] // Route for Details page with ID parameter;
        //[Route("Details/{id?}")] 
        //[Route("[action]/{id?}")] // Action token for the Details page; 
        //[Route("{id?}")] // Here we just have to pass the id in the shorthand of route;
        [Route("{id:int?}")] // This is Route Constraint used to restrict the type of passed value to an action;
        public int Details(int? id)
        {
            return id ?? 1; // Here we have used the Null-Coalescing Operator of C# that we will see later on!;
        }
    }
}
