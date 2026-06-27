using System.ComponentModel.DataAnnotations;

namespace BulgariaLandmarks.Core.Models;

public class FavoritePlace
{
    [Required] public int Id { get; set; }
    [Required, StringLength(18)] public string PlanNumber { get; set; } = string.Empty;
    [Required] public int LandmarkId { get; set; }
    [Required] public Landmark Landmark { get; set; } = null!;
    [Required, StringLength(80)] public string VisitorName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = string.Empty;
    [Required] public DateTime PlannedVisitDate { get; set; } = DateTime.Today.AddDays(7);
    [Required, StringLength(25)] public string Status { get; set; } = "Планирано";
    [Required, StringLength(500)] public string Notes { get; set; } = string.Empty;
    [Required] public DateTime CreatedOn { get; set; } = DateTime.Now;
}
