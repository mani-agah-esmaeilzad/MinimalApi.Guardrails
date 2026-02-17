using System.ComponentModel.DataAnnotations;

namespace MinimalApi.Guardrails.Sample;

public sealed record CreateWidgetRequest : IValidatableObject
{
    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string? Name { get; init; }

    [Range(1, 1000)]
    public int Quantity { get; init; }

    [Required]
    public AddressDto? ShippingAddress { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is not null && Name.Equals("forbidden", StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult("Name cannot be 'forbidden'.", new[] { nameof(Name) });
        }
    }
}

public sealed record AddressDto
{
    [Required]
    [StringLength(100)]
    public string? Line1 { get; init; }

    [Required]
    [StringLength(50)]
    public string? City { get; init; }

    [Required]
    [StringLength(2, MinimumLength = 2)]
    public string? State { get; init; }
}
