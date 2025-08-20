using System;

namespace DesignPattern.DecoratorPattern;

public class VegDelightPizza : BasePizza
{
    public override int cost()
    {
        return 250; // Cost of Veg Delight Pizza
    }
}

