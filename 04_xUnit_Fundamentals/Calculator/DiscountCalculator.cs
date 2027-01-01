namespace Calculator;
public class DiscountCalculator
{
    public decimal Apply(decimal price, decimal percent)
    {
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
        if (percent is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(percent));
        return price - price * percent / 100m;
    }
}
