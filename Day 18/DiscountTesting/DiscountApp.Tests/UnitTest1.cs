
using NUnit.Framework;
using DiscountApp;

namespace DiscountApp.Tests;

public class DiscountTests
{
    [Test]
    public void ApplyDiscounts_CouponAndLoyalty_ShouldApplyEachDiscountOnce()
    {
        decimal result = new DiscountService().ApplyDiscounts(
            1000m, 10m, 5m);

        Assert.That(result, Is.EqualTo(850m));
    }

    [Test]
    public void ApplyDiscounts_TotalDiscountExceedsCap_ShouldLimitDiscountToTwentyPercent()
    {
        decimal result = new DiscountService().ApplyDiscounts(
            1000m, 15m, 10m);

        Assert.That(result, Is.EqualTo(800m));
    }

    [Test]
    public void ApplyDiscounts_ZeroDiscounts_ShouldReturnOriginalPrice()
    {
        decimal result = new DiscountService().ApplyDiscounts(
            1000m, 0m, 0m);

        Assert.That(result, Is.EqualTo(1000m));
    }

    [Test]
    public void ApplyDiscounts_ExactlyTwentyPercent_ShouldApplyFullDiscount()
    {
        decimal result = new DiscountService().ApplyDiscounts(
            1000m, 15m, 5m);

        Assert.That(result, Is.EqualTo(800m));
    }

    [Test]
    public void ApplyDiscounts_ZeroPrice_ShouldReturnZero()
    {
        decimal result = new DiscountService().ApplyDiscounts(
            0m, 10m, 5m);

        Assert.That(result, Is.EqualTo(0m));
    }

[Test]
public void ApplyDiscounts_WeakAssertionExample_ShouldReturnExpectedPrice()
{
    decimal result = new DiscountService().ApplyDiscounts(
        1000m, 10m, 5m);

    Assert.That(result, Is.EqualTo(850m));
}

}
