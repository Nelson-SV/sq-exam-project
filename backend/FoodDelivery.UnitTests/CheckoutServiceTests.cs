using FoodDelivery.Database.Models;
using FoodDelivery.Database.Repositories;
using FoodDelivery.Service;
using FoodDelivery.Service.Models;
using Moq;

namespace FoodDelivery.UnitTests;

public class CheckoutServiceTests
{
    private readonly Mock<IOrderRepository> orders = new();
    private readonly Mock<IDeliveryPolicy> policy = new();
    private readonly CheckoutService checkout;
    private readonly CheckoutRequest request = new()
    {
        DistanceKm = 5,
        DeliveryType = DeliveryType.Express,
        Items = [new BasketItem(2, 1), new BasketItem(4, 1)]
    };

    public CheckoutServiceTests()
    {
        var menu = new Mock<IMenuRepository>();
        menu.Setup(m => m.GetMenuAsync()).ReturnsAsync(
        [
            new MenuItem { Id = 2, Name = "Chicken wrap", Price = 50 },
            new MenuItem { Id = 4, Name = "Margherita pizza", Price = 100 },
            new MenuItem { Id = 5, Name = "Soft drink", Price = 17 }
        ]);
        policy.Setup(p => p.Calculate(150, 5, DeliveryType.Express)).Returns(new Quote(150, 0, 15));
        checkout = new CheckoutService(menu.Object, orders.Object, policy.Object);
    }

    [Fact]
    public async Task GetQuoteAsync_ValidBasket_PricesItemsWithoutSaving()
    {
        var quote = await checkout.GetQuoteAsync(request);

        Assert.Equal(new Quote(150, 0, 15), quote);
        policy.Verify(p => p.Calculate(150, 5, DeliveryType.Express), Times.Once);
        orders.Verify(store => store.SaveAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task GetQuoteAsync_PizzaAndThreeDrinks_Passes151ToPolicy()
    {
        var basket = request with { Items = [new BasketItem(4, 1), new BasketItem(5, 3)] };
        policy.Setup(p => p.Calculate(151, 5, DeliveryType.Express)).Returns(new Quote(151, 0, 15));

        var quote = await checkout.GetQuoteAsync(basket);

        Assert.Equal(151, quote.Subtotal);
        policy.Verify(p => p.Calculate(151, 5, DeliveryType.Express), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_ValidBasket_SavesReceiptOnce()
    {
        var receipt = await checkout.PlaceOrderAsync(request);

        Assert.Equal(150, receipt.Subtotal);
        Assert.Equal(0, receipt.BaseFee);
        Assert.Equal(15, receipt.ExpressSurcharge);
        orders.Verify(store => store.SaveAsync(receipt), Times.Once);
    }

    [Fact]
    public async Task PlaceOrderAsync_PolicyRejectsOrder_DoesNotSave()
    {
        var tooFar = request with { DistanceKm = 6 };
        policy.Setup(p => p.Calculate(150, 6, DeliveryType.Express))
            .Throws(new CheckoutException("express_unavailable", "Express delivery is limited to 5 km."));

        var error = await Assert.ThrowsAsync<CheckoutException>(() => checkout.PlaceOrderAsync(tooFar));

        Assert.Equal("express_unavailable", error.Code);
        orders.Verify(store => store.SaveAsync(It.IsAny<Order>()), Times.Never);
    }
}
