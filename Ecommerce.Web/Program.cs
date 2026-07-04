using Ecommerce.Application.Interfaces;
using Ecommerce.Application.Services;
using Ecommerce.Persistance.Interfaces;
using Ecommerce.Persistance.Repositories;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers + Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Configure EF Core DbContext (reads connection string named "DefaultConnection")
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
}

// Register persistence and application services so DI can resolve dependencies
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Add default controller route with Product as controller and Create as action
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Create}/{id?}");

// Map Razor Pages
app.MapRazorPages();

app.Run();