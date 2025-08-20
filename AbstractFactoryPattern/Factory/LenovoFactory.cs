using DesignPattern.AbstractFactoryPattern.Devices;

namespace DesignPattern.AbstractFactoryPattern.Factory
{
    public class LenovoFactory : IDeviceFactory
    {
        public IDevice CreateMobile()
        {
            return new LenovoMobile();
        }

        public IDevice CreateLaptop()
        {
            return new LenovoLaptop();
        }

        public IDevice CreateDesktop()
        {
            return new LenovoDesktop();
        }
    }
}
