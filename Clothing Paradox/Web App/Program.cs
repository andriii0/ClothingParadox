using BLLClassLibrary.Managers;
using BLLClassLibrary.Interfaces.DALInterfaces;
using DAL;
using DALClassLibrary;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddScoped<IProductDAL, ProductDB>();
builder.Services.AddScoped<ProductManager>();
builder.Services.AddScoped<IUserDAL, UserDB>();
builder.Services.AddScoped<UserManager>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.MapFallbackToPage("/Products/MainPage");

app.Run();
