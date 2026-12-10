namespace ProductCatalog.API.Services
{
    public abstract class DiscountPolicy
    {
        public abstract string Name { get; }

        public abstract decimal Calculate(decimal baseAmount);
    }

    public class StandardDiscountPolicy : DiscountPolicy
    {
        public override string Name => "Standard";

        public override decimal Calculate(decimal baseAmount)
        {
            return baseAmount > 5000m ? baseAmount * 0.05m : 0m;
        }
    }

    public class PremiumDiscountPolicy : DiscountPolicy
    {
        public override string Name => "Premium";

        public override decimal Calculate(decimal baseAmount)
        {
            return baseAmount > 5000m ? baseAmount * 0.10m : 0m;
        }
    }
}
