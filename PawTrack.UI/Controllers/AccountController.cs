using Microsoft.AspNetCore.Mvc;

namespace PawTrack.UI.Controllers;

public class AccountController : Controller
{
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "admin" && password == "1234")
        {
            HttpContext.Session.SetString("user", username);
            return RedirectToAction("Index", "Home");
        }
        ViewBag.Error = "Invalid username or password.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
