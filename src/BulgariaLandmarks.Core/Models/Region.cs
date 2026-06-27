using System.ComponentModel.DataAnnotations;

namespace BulgariaLandmarks.Core.Models;

public class Region
{
    [Required] public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)] public string CenterCity { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Area { get; set; } = string.Empty;
    [Required, StringLength(400)] public string Description { get; set; } = string.Empty;
    [Required] public bool IsActive { get; set; } = true;
    public ICollection<Landmark> Landmarks { get; set; } = new List<Landmark>();
}
