using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopMind.Data;

namespace ShopMind.Areas.Admin.Controllers;

/// <summary>
/// Trang tổng quan khu vực Quản trị (/Admin/Dashboard).
/// Đã bật [Authorize(Roles = "Admin")]: khách chưa đăng nhập sẽ bị chuyển về /Account/Login,
/// tài khoản Customer thường cố vào sẽ bị chặn tại /Account/AccessDenied.
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbSeeder.RoleAdmin)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();
        ViewBag.OrderCount = await _context.Orders.CountAsync();
        ViewBag.FaqCount = await _context.FaqDocuments.CountAsync();
        return View();
    }
}
