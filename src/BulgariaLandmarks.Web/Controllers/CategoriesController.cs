using BulgariaLandmarks.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Web.Controllers;

public class CategoriesController(BulgariaLandmarksDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var categories = await db.Categories
            .Include(x => x.Landmarks)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(categories);
    }
}
