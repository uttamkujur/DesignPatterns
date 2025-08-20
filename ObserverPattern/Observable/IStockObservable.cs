
using DesignPattern.ObserverPattern.Observer;

namespace DesignPattern.ObserverPattern.Observable;
public interface IStockObservable
{
    public void RegisterObserver(INotificationObserver observer);
    public void UnregisterObserver(INotificationObserver observer);
    public void NotifyObservers();
    public void setStockCount(int price);
    public int getStockCount();

}   