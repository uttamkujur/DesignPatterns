using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.NullObjectPattern
{
    internal class Bike : IVehicle
    {
        public int getSeatingCapacity()
        {
            return 2;
        }

        public int getTankCapacity()
        {
            return 10;
        }
    }
}
