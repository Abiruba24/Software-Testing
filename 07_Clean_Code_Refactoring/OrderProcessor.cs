public class OrderProcessor
{
    private const decimal TaxRate = 0.05m;

    public decimal CalculateGrandTotal(decimal unitPrice, int quantity)
    {
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

        decimal subtotal = unitPrice * quantity;
        decimal tax = subtotal * TaxRate;
        return subtotal + tax;
    }
}
