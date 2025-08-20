using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.AbstractFactoryPattern.Devices
{
    public class HPMobile : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("HP Mobile");
        }
    }

    public class HPLaptop : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("HP Laptop");
        }
    }

    public class HPDesktop : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("HP Desktop");
        }
    }
}
