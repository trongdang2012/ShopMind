using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShopMind.Models;
using ShopMind.Services.Interfaces;

namespace ShopMind.Controllers;

/// <summary>
/// Minh họa luồng chuẩn để cả nhóm nắm vững khi vấn đáp:
/// View (Index.cshtml) <-- HomeController <-- IProductService <-- IProductRepository <-- ApplicationDbContext (SQL Server)
/// </summary>
public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var featuredProducts = await _productService.GetFeaturedProductsAsync(take: 8);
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
