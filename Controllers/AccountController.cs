using Microsoft.AspNetCore.Mvc;

namespace Uploader.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "pubuser" && password == "Pub_User1")
        {
            HttpContext.Session.SetString("Username", username);
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "The username or password is incorrect.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
