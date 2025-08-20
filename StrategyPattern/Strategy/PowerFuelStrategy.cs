using System;

namespace DesignPattern.StrategyPattern.Strategy;

public class PowerFuelStrategy : FuelStrategy
{
    public void Refuel()
    {
        Console.WriteLine("Refueling with power fuel.");
    }

}
