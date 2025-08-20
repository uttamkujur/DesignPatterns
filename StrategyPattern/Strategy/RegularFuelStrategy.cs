using System;

namespace DesignPattern.StrategyPattern.Strategy;

public class RegularFuelStrategy : FuelStrategy
{
    public void Refuel()
    {
        Console.WriteLine("Refueling with regular fuel.");
    }
}
