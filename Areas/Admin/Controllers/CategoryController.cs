using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMind.Data;
using ShopMind.Models.ViewModels.Category;
using ShopMind.Services.Interfaces;

namespace ShopMind.Areas.Admin.Controllers;

/// <summary>
/// Quản lý CRUD Danh mục sản phẩm trong Area Admin (/Admin/Category) — Thành viên C (Chặng 1).
/// Luồng chuẩn: View (.cshtml) -> CategoryController -> ICategoryService -> ICategoryRepository -> ApplicationDbContext.
/// </summary>
[Area("Admin")]
[Authorize(Roles = DbSeeder.RoleAdmin)]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword = null, bool? isActive = null)
    {
        var categories = await _categoryService.GetAllForAdminAsync(keyword, isActive);
        ViewBag.Keyword = keyword;
        ViewBag.IsActive = isActive;
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _categoryService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể tạo danh mục mới.");
            return View(model);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _categoryService.GetByIdForEditAsync(id);
        if (model == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy danh mục cần chỉnh sửa.";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _categoryService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Không thể cập nhật danh mục.");
            return View(model);
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Ẩn hoặc hiển thị lại danh mục (Soft Hide bằng cột IsActive thay vì xóa cứng khỏi SQL Server).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var result = await _categoryService.ToggleActiveAsync(id);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Chỉ cho phép xóa danh mục trống (0 sản phẩm); nếu đã có sản phẩm, Service sẽ chặn lại và yêu cầu dùng Ẩn (IsActive = false).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
