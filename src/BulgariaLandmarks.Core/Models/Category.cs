using System.ComponentModel.DataAnnotations;

namespace BulgariaLandmarks.Core.Models;

public class Category
{
    [Required] public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Description { get; set; } = string.Empty;
    [Required, StringLength(40)] public string Icon { get; set; } = "★";
    [Required, StringLength(20)] public string Color { get; set; } = "#2f855a";
    [Required] public bool IsActive { get; set; } = true;
    public ICollection<Landmark> Landmarks { get; set; } = new List<Landmark>();
}
