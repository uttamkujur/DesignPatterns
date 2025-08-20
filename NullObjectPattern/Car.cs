using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.NullObjectPattern
{
    public class Car : IVehicle
    {
        public int getSeatingCapacity()
        {
            return 6;
        }

        public int getTankCapacity()
        {
            return 45;
        }

    }

}

