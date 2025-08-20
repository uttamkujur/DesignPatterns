using System;
using DesignPattern.ObserverPattern.Observable;

namespace DesignPattern.ObserverPattern.Observer;

public class EmailObserver : INotificationObserver
{
    private string _email;
    public IStockObservable _stockObservable { get; set; }

    public EmailObserver(string email, IStockObservable stockObservable)
    {
        _email = email;
        _stockObservable = stockObservable;
    }

    public void Update()
    {
        SendEMail(_email);
    }

    public void SendEMail(string email_id)
    {
        Console.WriteLine($"Email notification sent to {email_id}. Product back in stock");
    }
}
