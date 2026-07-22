namespace QuoteFlow.Web.Models.Domain;

/// <summary>
/// Represents a sellable service or product that can be referenced by a <see cref="QuoteItem"/>.
/// </summary>
public class ServiceItem
{
    /// <summary>
    /// Unique identifier of the service item.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Display name of the service item.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Human-readable description of what the service item covers.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Default price of the service item before any quote-specific pricing is applied.
    /// </summary>
    public required decimal BasePrice { get; init; }
}
