using DesignPattern.ObserverPattern.Observer;

namespace DesignPattern.ObserverPattern.Observable;

public class PhoneObservable : IStockObservable
{
    public List<INotificationObserver> observers = new List<INotificationObserver>();
    public int stockCount;

    public void RegisterObserver(INotificationObserver observer)
    {
        observers.Add(observer);
    }

    public void UnregisterObserver(INotificationObserver observer)
    {
        observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in observers)
        {
            observer.Update();
            Console.WriteLine($"Notifying {observer} about stock change..." + "\n");
        }
    }

    public void setStockCount(int stockToAdd)
    {
        if (stockCount == 0)
        {
            NotifyObservers();
        }
        stockCount = stockCount + stockToAdd;
    }

    public int getStockCount()
    {
        return (int)stockCount;
    }
}