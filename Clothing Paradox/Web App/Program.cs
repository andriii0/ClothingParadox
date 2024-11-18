using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Strategies;
using DAL;
using DALClassLibrary;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Настройка сервисов
builder.Services.AddRazorPages();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; 
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
builder.Services.AddTransient<DiscountStrategyFactory>();
builder.Services.AddTransient<IDiscountDAL, DiscountDB>();
builder.Services.AddTransient<DiscountManager>();
builder.Services.AddTransient<IProductDAL, ProductDB>();
builder.Services.AddTransient<ProductManager>();
builder.Services.AddTransient<IUserDAL, UserDB>();
builder.Services.AddTransient<UserManager>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();  

app.MapRazorPages(); 

app.MapFallbackToPage("/Products/MainPage");

app.Run();