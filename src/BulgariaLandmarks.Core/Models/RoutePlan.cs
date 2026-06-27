using System.ComponentModel.DataAnnotations;

namespace BulgariaLandmarks.Core.Models;

public class RoutePlan
{
    [Required] public int Id { get; set; }
    [Required, StringLength(120)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(80)] public string RegionName { get; set; } = string.Empty;
    [Required, StringLength(40)] public string Duration { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Description { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Stops { get; set; } = string.Empty;
    [Required, StringLength(120)] public string SuitableFor { get; set; } = string.Empty;
    [Required, StringLength(80)] public string EstimatedBudget { get; set; } = string.Empty;
}
