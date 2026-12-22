
namespace DiscountApp;

public class DiscountService
{
    private const decimal MaximumDiscount = 20m;

    public decimal ApplyDiscounts(
        decimal price,
        decimal couponDiscount,
        decimal loyaltyDiscount)
    {
        decimal totalDiscount = Math.Min(
            couponDiscount + loyaltyDiscount,
            MaximumDiscount
        );

        decimal discountAmount = price * totalDiscount / 100;

        return price - discountAmount;
    }
}
