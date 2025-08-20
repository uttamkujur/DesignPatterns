using System;
using DesignPattern.StrategyPattern.Strategy;

namespace DesignPattern.StrategyPattern;

public class NormalVehicle : Vehicle
{
    public NormalVehicle(DriveStrategy _driveStrategy, FuelStrategy _fuelStrategy) : base(_driveStrategy,  _fuelStrategy)
    {
        // Initialize the normal vehicle with a specific drive strategy
        //_driveStrategy = new NormalDriveStrategy();
    }

}
