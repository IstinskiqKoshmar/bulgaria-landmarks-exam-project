using BulgariaLandmarks.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Web.Controllers;

public class RegionsController(BulgariaLandmarksDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var regions = await db.Regions
            .Include(x => x.Landmarks)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(regions);
    }
}
