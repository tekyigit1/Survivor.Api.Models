using System.ComponentModel.DataAnnotations;

namespace Survivor.Api.Models;

public class Category : BaseEntity
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;

    public ICollection<Competitor> Competitors { get; set; } = new List<Competitor>();
}
