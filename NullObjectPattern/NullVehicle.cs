using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.NullObjectPattern
{
    public class NullVehicle : IVehicle
    {
        public int getSeatingCapacity()
        {
            return 0;
        }

        public int getTankCapacity()
        {
            return 0;
        }
    }
}
