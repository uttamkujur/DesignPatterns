using System;

namespace DesignPattern.DecoratorPattern.Decorator;

public class MushroomDecorator : ToppingsDecorator
{
    private readonly BasePizza _basePizza;

    public MushroomDecorator(BasePizza basePizza)
    {
        _basePizza = basePizza;
    }

    public override int cost()
    {
        return _basePizza.cost() + 40; // Adding cost of mushrooms
    }

    public override int calories()
    {
        return _basePizza.calories() + 85;
    }
}
