using System;
using DesignPattern.StrategyPattern.Strategy;

namespace DesignPattern.StrategyPattern;

public class OffRoadVehicle : Vehicle
{
    public OffRoadVehicle() : base(new SportDriveStrategy(), new RegularFuelStrategy()) 
    {
        // Assuming a specific drive strategy for off-road vehicles
        //this.driveStrategy = new SportDriveStrategy();
    }   

}
