var builder = WebApplication.CreateBuilder(args);
//Step-1: Register for Controllers with view Service to use them in the application!:
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Step-2: Add MiddleWare for Attribute Based Routing:
app.MapControllers(); // This Middleware will allow you to use Attribute Based Routing!;

//app.MapGet("/", () => "Hello World!");

app.Run();
