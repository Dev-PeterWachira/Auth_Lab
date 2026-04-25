using PsTaskboard.Models;
using Microsoft.AspNetCore.Authentication.Cookies;  // Fixed namespace
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();

// TODO 1: Register cookie authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Content-Security-Policy", "frame-ancestors 'self' https://app.pluralsight.com ");
    context.Response.Headers.Remove("X-Frame-Options");
    await next();
});

app.UseRouting();

// TODO 2: Add authentication middleware
app.UseAuthentication();

// TODO 3: Add authorization middleware
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }