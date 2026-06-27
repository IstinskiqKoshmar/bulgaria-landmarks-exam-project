using System.ComponentModel.DataAnnotations;

namespace BulgariaLandmarks.Core.Models;

public class Landmark
{
    [Required] public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [Required] public int CategoryId { get; set; }
    [Required] public Category Category { get; set; } = null!;
    [Required] public int RegionId { get; set; }
    [Required] public Region Region { get; set; } = null!;
    [Required, StringLength(220)] public string ShortDescription { get; set; } = string.Empty;
    [Required, StringLength(1400)] public string Details { get; set; } = string.Empty;
    [Required, StringLength(160)] public string Location { get; set; } = string.Empty;
    [Required, StringLength(80)] public string WorkingHours { get; set; } = "Целогодишно";
    [Required, StringLength(80)] public string EntranceFee { get; set; } = "Безплатно";
    [Required] public bool IsFreeEntry { get; set; }
    [Required] public bool IsChildFriendly { get; set; }
    [Required, StringLength(80)] public string BestSeason { get; set; } = "Пролет и есен";
    [Required, StringLength(300)] public string TransportInfo { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Tips { get; set; } = string.Empty;
    [Required, Range(-90, 90)] public double Latitude { get; set; }
    [Required, Range(-180, 180)] public double Longitude { get; set; }
    [Required, Range(1, 5)] public double Rating { get; set; } = 4.5;
    [Required, Range(1, 24)] public int VisitDurationHours { get; set; } = 2;
    [Required, StringLength(80)] public string ImageLabel { get; set; } = "България";
    public ICollection<FavoritePlace> Favorites { get; set; } = new List<FavoritePlace>();
}
