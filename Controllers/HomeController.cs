using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Avaratra.FrontOffice.Models;

namespace Avaratra.FrontOffice.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        ViewData["Layout"] = "_LayoutAccueil";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Register()
    {
        ViewData["Layout"] = "_LayoutAccueil";
        List<Commune> communes = new Commune().getAll(null);
        return View(communes);
    }

    public IActionResult Login()
    {
        ViewData["Layout"] = "_LayoutAccueil";
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
