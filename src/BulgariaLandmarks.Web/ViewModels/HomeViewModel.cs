using BulgariaLandmarks.Core.Models;

namespace BulgariaLandmarks.Web.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<Region> Regions { get; set; } = [];
    public IReadOnlyList<Landmark> FeaturedLandmarks { get; set; } = [];
    public IReadOnlyList<RoutePlan> RoutePlans { get; set; } = [];
    public int LandmarkCount { get; set; }
    public int FavoriteCount { get; set; }
}

public class SearchResultsViewModel
{
    public string Query { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int? RegionId { get; set; }
    public bool FreeOnly { get; set; }
    public bool ChildFriendlyOnly { get; set; }
    public string Sort { get; set; } = "rating";
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<Region> Regions { get; set; } = [];
    public IReadOnlyList<Landmark> Landmarks { get; set; } = [];
}

public class FavoriteRequestViewModel
{
    public int LandmarkId { get; set; }
    public Landmark Landmark { get; set; } = null!;
    public string VisitorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime PlannedVisitDate { get; set; } = DateTime.Today.AddDays(7);
    public string Notes { get; set; } = "Добавено от страницата на забележителността.";
}
