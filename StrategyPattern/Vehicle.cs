using System;
using DesignPattern.StrategyPattern.Strategy;

namespace DesignPattern.StrategyPattern;

public class Vehicle
{
    public DriveStrategy driveStrategy;
    public FuelStrategy fuelStrategy;

    public Vehicle(DriveStrategy _driveStrategy, FuelStrategy _fuelStrategy)
    {
        fuelStrategy = _fuelStrategy;
        driveStrategy = _driveStrategy;
    }

    public void Drive()
    {
        driveStrategy.Drive();
    }
    public void Refuel()
    {
        fuelStrategy.Refuel();
    }

}
