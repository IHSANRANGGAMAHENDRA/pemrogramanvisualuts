using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VapeStore.Models;
using VapeStore.Services;
using MongoDB.Driver;

namespace VapeStore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MongoService _mongoService;

    public HomeController(ILogger<HomeController> logger, MongoService mongoService)
    {
        _logger = logger;
        _mongoService = mongoService;
    }

    public IActionResult Index()
    {
        var featuredProducts = _mongoService.Produks.Find(_ => true).Limit(6).ToList();
        return View(featuredProducts);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
