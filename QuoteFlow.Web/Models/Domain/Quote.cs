namespace QuoteFlow.Web.Models.Domain;

/// <summary>
/// Represents a quote issued to a customer, composed of one or more <see cref="QuoteItem"/> lines
/// with optional discount and VAT calculations applied.
/// </summary>
public class Quote
{
    /// <summary>
    /// Unique, human-referenceable number identifying the quote.
    /// </summary>
    public required string QuoteNumber { get; init; }

    /// <summary>
    /// Date and time the quote was created.
    /// </summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    /// Name of the customer the quote is issued to.
    /// </summary>
    public required string CustomerName { get; init; }

    /// <summary>
    /// Name of the customer's company, if applicable.
    /// </summary>
    public string? CompanyName { get; init; }

    /// <summary>
    /// Line items included in the quote.
    /// </summary>
    public List<QuoteItem> Items { get; init; } = [];

    /// <summary>
    /// Percentage discount (0-100) applied to the quote's <see cref="Subtotal"/>.
    /// </summary>
    public decimal DiscountPercentage { get; init; }

    /// <summary>
    /// Whether VAT should be applied when calculating the <see cref="GrandTotal"/>.
    /// </summary>
    public bool ApplyVat { get; init; }

    /// <summary>
    /// VAT percentage rate applied when <see cref="ApplyVat"/> is <see langword="true"/>.
    /// </summary>
    public decimal VatRate { get; init; }

    /// <summary>
    /// Sum of all <see cref="QuoteItem.TotalPrice"/> values across <see cref="Items"/>, before discount and VAT.
    /// </summary>
    public decimal Subtotal => Items.Sum(item => item.TotalPrice);

    /// <summary>
    /// Amount deducted from the <see cref="Subtotal"/> based on <see cref="DiscountPercentage"/>.
    /// </summary>
    public decimal DiscountAmount => Subtotal * DiscountPercentage / 100m;

    /// <summary>
    /// VAT amount calculated on the discounted subtotal when <see cref="ApplyVat"/> is <see langword="true"/>; otherwise zero.
    /// </summary>
    public decimal VatAmount => ApplyVat ? (Subtotal - DiscountAmount) * VatRate / 100m : 0m;

    /// <summary>
    /// Final payable amount after discount and VAT have been applied.
    /// </summary>
    public decimal GrandTotal => Subtotal - DiscountAmount + VatAmount;
}
