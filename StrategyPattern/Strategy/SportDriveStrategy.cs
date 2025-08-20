using System;

namespace DesignPattern.StrategyPattern.Strategy;

public class SportDriveStrategy : DriveStrategy
{
    public void Drive()
    {
        Console.WriteLine("Driving with sport strategy.");
    }
}


