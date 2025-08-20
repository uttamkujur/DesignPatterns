using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.NullObjectPattern
{
    public class VehicleFactory
    {   
        public IVehicle GetVehicleObject(string vehicleType)
        {
            if (vehicleType.Equals("Car", StringComparison.OrdinalIgnoreCase))
            {
                return new Car();
            }
            else if (vehicleType.Equals("Bike", StringComparison.OrdinalIgnoreCase))
            {
                return new Bike();
            }
            else
            {
                return new NullVehicle();
            }
        }
    }
}
