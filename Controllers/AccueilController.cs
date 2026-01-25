using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Avaratra.FrontOffice.Models;

namespace Avaratra.FrontOffice.Controllers;

public class AccueilController : Controller
{
    private readonly ILogger<AccueilController> _logger;

    public AccueilController(ILogger<AccueilController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }
}
