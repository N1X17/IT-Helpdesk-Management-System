using System.ComponentModel.DataAnnotations;
using ITHMS.Models.Enums;

namespace ITHMS.Models.Api;

public class TicketRequest : IValidatableObject
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = "";

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = "";

    [Required]
    public string Category { get; set; } = "";

    [Required]
    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority? Priority { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title != null && Title.Trim().Length < 5)
            yield return new ValidationResult("Title must contain at least 5 characters.", new[] { nameof(Title) });

        if (Description != null && Description.Trim().Length < 10)
            yield return new ValidationResult("Description must contain at least 10 characters.", new[] { nameof(Description) });

        if (Category is not ("Hardware" or "Software" or "Network" or "Account" or "Other"))
            yield return new ValidationResult("Please select a valid category.", new[] { nameof(Category) });
    }
}
