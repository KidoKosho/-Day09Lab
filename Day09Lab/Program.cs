using Day09Lab.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ?? Ðang ký MVC
builder.Services.AddControllersWithViews();

// ?? Ðang ký DbContext (thay th? cho Startup)
builder.Services.AddDbContext<ShoppingCartDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShoppingCart")));

var app = builder.Build();

// ?? C?u hình pipeline request
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();