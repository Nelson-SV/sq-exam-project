using FoodDelivery.Service;
using FoodDelivery.Service.Models;

namespace FoodDelivery.UnitTests;

public class DeliveryPolicyTests
{
    private readonly DeliveryPolicy policy = new();

    [Theory]
    [InlineData(50, 20)]
    [InlineData(51, 20)]
    [InlineData(149, 20)]
    [InlineData(150, 0)]
    [InlineData(151, 0)]
    public void Calculate_StandardDelivery_AppliesBaseFeeBySubtotal(int subtotal, int expectedFee)
    {
        var quote = policy.Calculate(subtotal, 5, DeliveryType.Standard);

        Assert.Equal(expectedFee, quote.BaseFee);
    }

    [Fact]
    public void Calculate_BelowMinimum_RejectsOrder()
    {
        var error = Assert.Throws<CheckoutException>(() => policy.Calculate(49, 5, DeliveryType.Standard));

        Assert.Equal("minimum_order", error.Code);
    }

    [Fact]
    public void Calculate_ExpressBeyondFiveKm_RejectsOrder()
    {
        var error = Assert.Throws<CheckoutException>(() => policy.Calculate(150, 6, DeliveryType.Express));

        Assert.Equal("express_unavailable", error.Code);
    }

    [Theory]
    [InlineData(5, DeliveryType.Express, 15, 165)]
    [InlineData(6, DeliveryType.Standard, 0, 150)]
    public void Calculate_AtFreeDeliveryThreshold_WaivesOnlyBaseFee(
        int distanceKm, DeliveryType type, int expectedSurcharge, int expectedTotal)
    {
        var quote = policy.Calculate(150, distanceKm, type);

        Assert.Equal(0, quote.BaseFee);
        Assert.Equal(expectedSurcharge, quote.ExpressSurcharge);
        Assert.Equal(expectedTotal, quote.Total);
    }
}
