using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using DAL;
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

builder.Services.AddScoped<IProductDAL, ProductDB>();
builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<IUserDAL, UserDB>();
builder.Services.AddScoped<UserManager>();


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