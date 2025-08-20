// See https://aka.ms/new-console-template for more information
using DesignPattern.DecoratorPattern;
using DesignPattern.DecoratorPattern.Decorator;
using DesignPattern.FactoryPattern;
using DesignPattern.ObserverPattern.Observable;
using DesignPattern.ObserverPattern.Observer;
using DesignPattern.StrategyPattern;
using DesignPattern.StrategyPattern.Strategy;

Console.WriteLine("Hello, World!");



#region Strategy Design Pattern
/**
//Define the strategy in the consructor 
Vehicle vehicleSports = new SportsVehicle();
Console.WriteLine(nameof(vehicleSports));
vehicleSports.Drive();
vehicleSports.Refuel();
Console.WriteLine("\n");


Vehicle vehicleOffroad = new OffRoadVehicle();
Console.WriteLine(nameof(vehicleOffroad));
vehicleOffroad.Drive();
vehicleOffroad.Refuel();
Console.WriteLine("\n");

//Pass the strategy as parameter to the constructor 
Vehicle vehicleGoods = new GoodsVehicle(new NormalDriveStrategy(), new PowerFuelStrategy());
Console.WriteLine(nameof(vehicleGoods));
vehicleGoods.Drive();
vehicleGoods.Refuel();
Console.WriteLine("\n");


Vehicle vehicleNormal = new NormalVehicle(new NormalDriveStrategy(), new RegularFuelStrategy());
Console.WriteLine(nameof(vehicleNormal));
vehicleNormal.Drive();
vehicleNormal.Refuel();
Console.WriteLine("\n");**/
#endregion

#region  Observer Design Pattern

// IStockObservable observable = new PhoneObservable();
// Console.WriteLine("Observer Design Pattern Example\n");

// INotificationObserver mobileObserver = new MobileObsever("1234567890", observable);

// INotificationObserver mobileObserver_2 = new MobileObsever("987654321", observable);

// INotificationObserver emailObserver = new EmailObserver("abcd@gmail.com", observable);

// INotificationObserver emailObserver_2 = new EmailObserver("xyz@gmail.com", observable);

// observable.RegisterObserver(mobileObserver);
// observable.RegisterObserver(mobileObserver_2);  

// observable.RegisterObserver(emailObserver);
// observable.RegisterObserver(emailObserver_2);

// observable.setStockCount(10);


#endregion

#region Decorator pattern

// BasePizza farmHousewithExtraCheese = new ExtraCheeseDecorator(new FarmhousePizza());
// Console.WriteLine($"Farmhouse Pizza with Extra Cheese cost: {farmHousewithExtraCheese.cost()}");

#endregion

#region Factory Pattern

ShapeFactory shapeFactory = new ShapeFactory();
IShape shape = shapeFactory.GetShapeObject("Rectangle");
shape.Draw();        

shape = shapeFactory.GetShapeObject("Circle");
shape.Draw();

IShape shaper = shapeFactory.GetShapeObject(string.Empty); 
try
{
    shaper.Draw();
} 
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

Console.WriteLine("abcdef");

#endregion