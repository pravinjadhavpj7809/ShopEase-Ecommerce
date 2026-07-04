using Microsoft.EntityFrameworkCore;
using ShopEase_Ecommerce.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session service
builder.Services.AddSession();

// Add distributed memory cache (needed for session)
builder.Services.AddDistributedMemoryCache();

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ShopEaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("abc")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true; // Prevents client-side script access
    options.Cookie.IsEssential = true; // Ensures session cookie is always stored
});




var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

//app.Use(async (context, next) =>
//{
//    context.Items["OrderCount"] = context.Session.GetInt32("OrderCount") ?? 0;
//    await next.Invoke();
//});

app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=HomePage}/{id?}");

app.Run();
