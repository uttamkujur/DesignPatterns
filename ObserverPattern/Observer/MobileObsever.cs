using DesignPattern.ObserverPattern.Observable;

namespace DesignPattern.ObserverPattern.Observer;

public class MobileObsever : INotificationObserver
{
    private string _mobileNumber;
    public IStockObservable _stockObservable { get; set; }

    public MobileObsever(string mobileNumber, IStockObservable stockObservable)
    {
        _mobileNumber = mobileNumber;
        _stockObservable = stockObservable;
    }

    public void Update()
    {
        SendMobileNotification(_mobileNumber);
    }

    public void SendMobileNotification(string mobileNumber)
    {
        Console.WriteLine($"Mobile notification sent to {mobileNumber}. Product back in stock");
    }

}
