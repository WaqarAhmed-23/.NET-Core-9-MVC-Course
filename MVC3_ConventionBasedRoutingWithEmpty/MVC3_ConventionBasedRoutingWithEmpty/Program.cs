// ******** Convention Based Routing in Empty .NET Core Application 
var builder = WebApplication.CreateBuilder(args);
// Here we have to add/register the service to use controller and views in the application;
builder.Services.AddControllersWithViews();

var app = builder.Build();
//app.MapGet("/", () => "Hello World!");

// This Middleware will add the default route to the Home/Index/id? the id here is optional/NullAble;
//app.MapDefaultControllerRoute();

app.MapControllerRoute(
    name: "default", 

    // This is also called as root template!:
    pattern: "{controller=Home}/{action=Index}/{id?}" // Custom convention for empty application;
);
app.Run();
