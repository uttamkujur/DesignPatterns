using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.AbstractFactoryPattern.Devices
{
    public class LenovoMobile : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("Lenovo Mobile");
        }
    }

    public class LenovoLaptop : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("Lenovo Laptop");
        }
    }

    public class LenovoDesktop : IDevice
    {
        public void GetDetails()
        {
            Console.WriteLine("Lenovo Desktop");
        }
    }
}
