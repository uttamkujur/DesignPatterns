namespace DesignPattern.AbstractFactoryPattern
{
    public interface IDeviceFactory
    {
        IDevice CreateMobile();
        IDevice CreateLaptop();
        IDevice CreateDesktop();
    }
}
