using BulgariaLandmarks.Data;
using BulgariaLandmarks.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Web.Controllers;

public class HomeController(BulgariaLandmarksDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            Regions = await db.Regions.OrderBy(x => x.Name).ToListAsync(),
            FeaturedLandmarks = await db.Landmarks
                .Include(x => x.Category)
                .Include(x => x.Region)
                .OrderByDescending(x => x.Rating)
                .Take(6)
                .ToListAsync(),
            RoutePlans = await db.RoutePlans.OrderBy(x => x.Title).Take(4).ToListAsync(),
            LandmarkCount = await db.Landmarks.CountAsync(),
            FavoriteCount = await db.FavoritePlaces.CountAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Search(string query = "", int? categoryId = null, int? regionId = null, bool freeOnly = false, bool childFriendlyOnly = false, string sort = "rating")
    {
        var landmarksQuery = db.Landmarks
            .Include(x => x.Category)
            .Include(x => x.Region)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var normalized = query.Trim();
            landmarksQuery = landmarksQuery.Where(x =>
                x.Name.Contains(normalized) ||
                x.Location.Contains(normalized) ||
                x.ShortDescription.Contains(normalized) ||
                x.Details.Contains(normalized) ||
                x.Category.Name.Contains(normalized) ||
                x.Region.Name.Contains(normalized));
        }

        if (categoryId.HasValue) landmarksQuery = landmarksQuery.Where(x => x.CategoryId == categoryId);
        if (regionId.HasValue) landmarksQuery = landmarksQuery.Where(x => x.RegionId == regionId);
        if (freeOnly) landmarksQuery = landmarksQuery.Where(x => x.IsFreeEntry);
        if (childFriendlyOnly) landmarksQuery = landmarksQuery.Where(x => x.IsChildFriendly);

        landmarksQuery = sort switch
        {
            "name" => landmarksQuery.OrderBy(x => x.Name),
            "duration" => landmarksQuery.OrderBy(x => x.VisitDurationHours),
            "region" => landmarksQuery.OrderBy(x => x.Region.Name).ThenBy(x => x.Name),
            _ => landmarksQuery.OrderByDescending(x => x.Rating)
        };

        var model = new SearchResultsViewModel
        {
            Query = query,
            CategoryId = categoryId,
            RegionId = regionId,
            FreeOnly = freeOnly,
            ChildFriendlyOnly = childFriendlyOnly,
            Sort = sort,
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync(),
            Regions = await db.Regions.OrderBy(x => x.Name).ToListAsync(),
            Landmarks = await landmarksQuery.ToListAsync()
        };

        return View("SearchResults", model);
    }

    public IActionResult Error() => View();
}
