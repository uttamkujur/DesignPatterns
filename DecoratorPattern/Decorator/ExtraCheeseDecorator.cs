using System;

namespace DesignPattern.DecoratorPattern.Decorator;

public class ExtraCheeseDecorator : ToppingsDecorator
{
    private readonly BasePizza _basePizza;

    public ExtraCheeseDecorator(BasePizza basePizza)
    {
        _basePizza = basePizza;
    }

    public override int cost()
    {
        return _basePizza.cost() + 50; 
    }

    public override int calories()
    {
        return _basePizza.calories() + 112; 
    }
}
