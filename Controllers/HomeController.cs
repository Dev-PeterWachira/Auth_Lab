using Microsoft.AspNetCore.Mvc;

namespace PsTaskboard.Controllers;

// TODO 5: Keep the Home page public.
// Apply the [AllowAnonymous] attribute to this controller so it
// remains accessible without authentication.
[AllowAnonymous]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
