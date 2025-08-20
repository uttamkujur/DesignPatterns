using System;

namespace DesignPattern.DecoratorPattern;

public class FarmhousePizza : BasePizza
{
    public override int cost()
    {
        return 200; // Cost of Farmhouse Pizza
    }
}       

