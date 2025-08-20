using System;

namespace DesignPattern.StrategyPattern.Strategy;

public class SportsVehicle : Vehicle
{
    public SportsVehicle() : base(new SportDriveStrategy(), new PowerFuelStrategy())
    {
        // Initialize the sports vehicle with a specific drive strategy
        //_driveStrategy = new SportDriveStrategy();
    }
}
