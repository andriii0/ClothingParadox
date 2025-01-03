using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Strategies;
using DAL;
using DALClassLibrary;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; 
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15); //15 minutes
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddTransient<DiscountStrategyFactory>();
builder.Services.AddTransient<IDiscountDAL, DiscountDB>();
builder.Services.AddTransient<DiscountManager>();
builder.Services.AddTransient<ITagDAL, TagDB>();
builder.Services.AddTransient<TagManager>();
builder.Services.AddTransient<IProductImageDAL, ProductImageDB>();
builder.Services.AddTransient<IProductDAL, ProductDB>();
builder.Services.AddTransient<ProductManager>();
builder.Services.AddTransient<IUserDAL, UserDB>();
builder.Services.AddTransient<UserManager>();
builder.Services.AddTransient<IOrderDAL, OrderDB>();
builder.Services.AddTransient<OrderManager>();




var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); 
app.UseAuthentication(); 
app.UseAuthorization();  

app.MapRazorPages(); 

app.MapFallbackToPage("/Products/Index");

app.Run();