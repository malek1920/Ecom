using Ecom.Core.Entities;
using Ecom.Core.Entities.Order;
using Ecom.Core.Entities.Product;
using Ecom.infrastructure.Repositries;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace Ecom.Tests;

public class BusinessTests
{
    [Fact]
    public void Total_adds_delivery()
    {
        var order = new Orders { SubTotal = 100m, deliveryMethod = new DeliveryMethod { Price = 15m } };
        Assert.Equal(115m, order.GetTotal());
    }

    [Theory]
    [InlineData(3.24, 3)]
    [InlineData(3.25, 3.5)]
    [InlineData(4.75, 5)]
    public void Average_is_rounded_to_the_nearest_half_star(double input, double expected)
        => Assert.Equal(expected, Rating.RoundAverage(input));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Order_rejects_nonpositive_quantities(int quantity)
        => Assert.Throws<OrderValidationException>(() => OrderItem.FromProduct(new Product(), quantity));

    [Fact]
    public void Order_rejects_unavailable_products()
        => Assert.Throws<OrderValidationException>(() => OrderItem.FromProduct(null, 1));

    [Fact]
    public async Task Failed_checkout_keeps_the_basket_and_parallel_checkouts_consume_it_once()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var baskets = new CustomerBasketRepositry(cache);
        await baskets.UpdateBasketAsync(new CustomerBasket("checkout"));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            baskets.CheckoutAsync<int>("checkout", _ => Task.FromException<int>(new InvalidOperationException())));
        var results = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ =>
            baskets.CheckoutAsync("checkout", async basket => { await Task.Yield(); return basket != null; })));
        Assert.Single(results, result => result);
        Assert.Null(await baskets.GetBasketAsync("checkout"));
    }

    [Fact]
    public async Task Baskets_are_isolated_and_can_be_emptied()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var baskets = new CustomerBasketRepositry(cache);
        var basket = new CustomerBasket("a") { basketItems = [new BasketItem { Id = 7, Qunatity = 2 }] };
        await baskets.UpdateBasketAsync(basket);
        basket.basketItems.Clear();
        Assert.Equal(2, (await baskets.GetBasketAsync("a")).basketItems.Single().Qunatity);
        Assert.Null(await baskets.GetBasketAsync("b"));
        await baskets.DeleteBasketAsync("a");
        Assert.Null(await baskets.GetBasketAsync("a"));
    }
}
