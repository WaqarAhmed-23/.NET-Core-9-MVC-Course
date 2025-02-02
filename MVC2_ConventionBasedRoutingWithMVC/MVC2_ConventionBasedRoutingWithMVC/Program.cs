var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
// ******** Convention Based Routing using MVC WebApplication ********
app.MapControllerRoute(
    name: "default",
    // This is Convention Based Routing:
    pattern: "{controller=Home}/{action=Index}/{id?}") // This is called as convention;
    .WithStaticAssets();


app.Run();
