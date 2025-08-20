using System;

namespace DesignPattern.StrategyPattern.Strategy;

public class NormalDriveStrategy : DriveStrategy
{
    public void Drive()
    {
        Console.WriteLine("Driving with normal strategy.");
    }
}
