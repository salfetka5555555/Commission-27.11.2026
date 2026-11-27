using BudgetCalculator.Controllers;
using BudgetCalculator.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BudgetCalculator.Tests;

public class BudgetControllerTests
{
    private readonly BudgetController _controller = new();

    [Fact]
    public void Calculate_HappyPath_ReturnsOkAnd500()
    {
        var request = new BudgetRequest
        {
            DailyCost = 100m,
            Days = 5,
            IncludeInsurance = false
        };

        var result = _controller.Calculate(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(500m, GetTotal(okResult.Value));
    }

    [Fact]
    public void Calculate_WithInsurance_ReturnsOkAndAdds5Percent()
    {
        var request = new BudgetRequest
        {
            DailyCost = 100m,
            Days = 5,
            IncludeInsurance = true
        };

        var result = _controller.Calculate(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(525m, GetTotal(okResult.Value));
    }

    [Fact]
    public void Calculate_WithNegativeDays_ReturnsBadRequest()
    {
        var request = new BudgetRequest
        {
            DailyCost = 100m,
            Days = -1,
            IncludeInsurance = false
        };

        var result = _controller.Calculate(request);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        Assert.Equal(
            "Количество дней должно быть больше нуля.",
            badRequestResult.Value);
    }

    [Fact]
    public void Calculate_WithZeroDailyCost_ReturnsOkAndZero()
    {
        var request = new BudgetRequest
        {
            DailyCost = 0m,
            Days = 5,
            IncludeInsurance = false
        };

        var result = _controller.Calculate(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(0m, GetTotal(okResult.Value));
    }

    [Fact]
    public void Calculate_WithDecimalDailyCost_CalculatesToCentsCorrectly()
    {
        var request = new BudgetRequest
        {
            DailyCost = 100.50m,
            Days = 3,
            IncludeInsurance = false
        };

        var result = _controller.Calculate(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(301.50m, GetTotal(okResult.Value));
    }

    private static decimal GetTotal(object? response)
    {
        var typedResponse = Assert.IsType<BudgetCalculationResponse>(response);
        return typedResponse.TotalAmount;
    }
}
