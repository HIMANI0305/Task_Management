using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Services;
using TaskManagement.Models.ViewModels;

namespace TaskManagement.MVC.Controllers;

public class AccountController : Controller
{
    private readonly ApiServices _apiServices;

    public AccountController(ApiServices apiServices)
    {
        _apiServices = apiServices;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _apiServices.LoginAsync(model.Email, model.Password);
        
        if (result.HasValue)
        {
            var json = result.Value;
            var token = json.GetProperty("token").GetString();
            var employee = json.GetProperty("employee");

            HttpContext.Session.SetString("JWTToken", token ?? "");
            HttpContext.Session.SetInt32("EmpID", employee.GetProperty("empID").GetInt32());
            HttpContext.Session.SetString("Name", employee.GetProperty("name").GetString() ?? "");
            HttpContext.Session.SetString("Role", employee.GetProperty("role").GetString() ?? "");
            HttpContext.Session.SetString("Email", employee.GetProperty("email").GetString() ?? "");

            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError("", "Invalid credentials");
        return View(model);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}
