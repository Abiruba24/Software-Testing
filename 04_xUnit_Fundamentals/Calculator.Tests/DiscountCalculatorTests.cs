using Calculator;
using Xunit;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _sut = new();

    [Fact]
    public void Apply_WithTenPercentDiscount_ReturnsExpectedAmount()
    {
        var result = _sut.Apply(1000m, 10m);
        Assert.Equal(900m, result);
    }

    [Theory]
    [InlineData(100, 0, 100)]
    [InlineData(100, 25, 75)]
    [InlineData(200, 50, 100)]
    [InlineData(80, 100, 0)]
    public void Apply_ReturnsExpectedForValidInputs(decimal price, decimal percent, decimal expected)
    {
        Assert.Equal(expected, _sut.Apply(price, percent));
    }

    [Fact]
    public void Apply_NegativePrice_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Apply(-1, 10));
    }
}
