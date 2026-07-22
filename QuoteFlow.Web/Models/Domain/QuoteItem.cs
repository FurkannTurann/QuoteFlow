namespace QuoteFlow.Web.Models.Domain;

/// <summary>
/// Represents a single line item within a <see cref="Quote"/>, pairing a
/// <see cref="Domain.ServiceItem"/> with the quantity and price agreed for that quote.
/// </summary>
public class QuoteItem
{
    /// <summary>
    /// The service or product being quoted.
    /// </summary>
    public required ServiceItem ServiceItem { get; init; }

    /// <summary>
    /// Number of units of the service item being quoted.
    /// </summary>
    public required int Quantity { get; init; }

    /// <summary>
    /// Price per unit for this quote, which may differ from the service item's <see cref="Domain.ServiceItem.BasePrice"/>.
    /// </summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>
    /// Total price for this line item, calculated as <see cref="UnitPrice"/> multiplied by <see cref="Quantity"/>.
    /// </summary>
    public decimal TotalPrice => UnitPrice * Quantity;
}
