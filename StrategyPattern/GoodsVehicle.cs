using System;
using DesignPattern.StrategyPattern.Strategy;

namespace DesignPattern.StrategyPattern;

public class GoodsVehicle : Vehicle
{
    public GoodsVehicle(DriveStrategy _driveStrategy, FuelStrategy _fuelStrategy) : base(_driveStrategy, _fuelStrategy)
    {
        // Initialize the goods vehicle with a specific drive strategy
        //_driveStrategy = new NormalDriveStrategy();
    }
}
