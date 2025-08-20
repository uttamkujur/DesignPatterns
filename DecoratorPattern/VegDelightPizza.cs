using System;

namespace DesignPattern.DecoratorPattern;

public class VegDelightPizza : BasePizza
{
    public override int cost()
    {
        return 250; 
    }

    public override int calories()
    {
        return 532; 
    }
}


