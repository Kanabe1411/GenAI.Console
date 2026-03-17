using Xunit;
using GenAILLM;

public class CalculatorTests
{
    private readonly Calculator _calculator = new Calculator();

    [Fact]
    public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
    {
        var result = _calculator.Add(2, 3);
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_TwoNegativeNumbers_ReturnsCorrectSum()
    {
        var result = _calculator.Add(-2, -3);
        Assert.Equal(-5, result);
    }

    [Fact]
    public void Add_WithZero_ReturnsOriginalNumber()
    {
        var result = _calculator.Add(5, 0);
        Assert.Equal(5, result);
    }

    [Fact]
    public void Subtract_TwoNumbers_ReturnsCorrectResult()
    {
        var result = _calculator.Subtract(10, 4);
        Assert.Equal(6, result);
    }

    [Fact]
    public void Multiply_TwoNumbers_ReturnsCorrectResult()
    {
        var result = _calculator.Multiply(3, 4);
        Assert.Equal(12, result);
    }
}