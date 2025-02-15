var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// ******** Map HTTP Method in Routing ********
// Note: As we know that Routing = URL + HTTP Methods, so, all these methods are associated with specific HTTP request only Map method can handle all the HTTP requests;
// Map HTTP methods in routing for simple logic:
//app.Map("/Home", () => "Hello World!");
//app.MapGet("/Home", () => "Hello World! - GET Request");
//app.MapPost("/Home", () => "Hello World! - POST Request");
//app.MapPut("/Home", () => "Hello World! - PUT Request");
//app.MapPatch("/Home", () => "Hello World! - PATCH Request");
//app.MapDelete("/Home", () => "Hello World! - DELETE Request");

// Map HTTP methods in routing for the complex logic:
app.UseRouting(); // Middleware for using the routing;

// Middleware for using endpoints:
app.UseEndpoints(endpoints =>
{
    // Note: HTTP context argument will store all the information of URL that got hitted by the user; 
    // Endpoint for HTTP GET request:
    endpoints.MapGet("/Home", async (context) =>
    {
        await context.Response.WriteAsync("This is home page - GET Request");
    });
    
    // Endpoint for HTTP POST request:
    endpoints.MapPost("/Home", async (context) =>
    {
        await context.Response.WriteAsync("This is home page - POST Request");
    });

    // Endpoint for HTTP PUT request:
    endpoints.MapPut("/Home", async (context) =>
    {
        await context.Response.WriteAsync("This is home page - PUT Request");
    });
    
    // Endpoint for HTTP PATCH request:
    endpoints.MapPatch("/Home", async (context) =>
    {
        await context.Response.WriteAsync("This is home page - PATCH Request");
    }); 
    
    // Endpoint for HTTP DELETE request:
    endpoints.MapDelete("/Home", async (context) =>
    {
        await context.Response.WriteAsync("This is home page - DELETE Request");
    });
});

// Handling the root HTTP request URL:
app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Sorry, Page not found :(");
});
app.Run();
