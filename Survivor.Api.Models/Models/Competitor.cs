using System.ComponentModel.DataAnnotations;

namespace Survivor.Api.Models;

public class Competitor : BaseEntity
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = null!;

    public int CategoryId { get; set; }           // FK
    public Category Category { get; set; } = null!;
}
