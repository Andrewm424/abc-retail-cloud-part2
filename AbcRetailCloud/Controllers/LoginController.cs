using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Needed for HttpContext.Session


public class LoginController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Login(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return RedirectToAction("Index");

        HttpContext.Session.SetString("Role", role);

        if (role == "Admin")
            return RedirectToAction("Index", "Product");
        else
            return RedirectToAction("Index", "CustomerShop");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}
