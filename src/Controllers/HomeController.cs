using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YTDAkademi.Models;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly GoogleOAuthSettings _googleOAuthSettings;

    public HomeController(ILogger<HomeController> logger, GoogleOAuthSettings googleOAuthSettings)
    {
        _logger = logger;
        _googleOAuthSettings = googleOAuthSettings;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        ViewBag.GoogleLoginEnabled = IsGoogleLoginEnabled();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Login()
    {
        ViewBag.GoogleLoginEnabled = IsGoogleLoginEnabled();
        return View();
    }

    public IActionResult ForgotPassword()
    {
        return View();
    }

    public IActionResult ResetPassword()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private bool IsGoogleLoginEnabled()
    {
        return _googleOAuthSettings.IsConfigured;
    }
}
