var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// ******** Middlewares ********

//app.MapGet("/", () => "Hello World!");

// By using "Use()" midddleware we can call the multiple middlewares as well, it takes "next" argument inside the callback function to execute second one;
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("This is custom middleware by using Use() middleware it already taken the next parameter inside callback function, so next middleware will be executed!\n");
    await next(context);
});
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Hello this is another custom middleware by using Use() middleware :)\n");
    await next(context);
});

app.Run(async (context) =>
{
    await context.Response.
    WriteAsync("This is Custom middleware by using Run() middleware we cannot create another middleware here!\n");
});

/*
// This will throws an error:
app.Run(async (context) =>
{
    await context.Response.WriteAsync("Test Run Another!");
}); 
*/
// This middleware will run the server or Application:
app.Run();
