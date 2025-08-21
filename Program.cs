// See https://aka.ms/new-console-template for more information
using DesignPattern.AbstractFactoryPattern;
using DesignPattern.AbstractFactoryPattern.Factory;
using DesignPattern.ChainOfResponsibilityPattern;
using DesignPattern.DecoratorPattern;
using DesignPattern.DecoratorPattern.Decorator;
using DesignPattern.FactoryPattern;
using DesignPattern.NullObjectPattern;
using DesignPattern.ObserverPattern.Observable;
using DesignPattern.ObserverPattern.Observer;
using DesignPattern.StrategyPattern;
using DesignPattern.StrategyPattern.Strategy;

Console.WriteLine("Design Patterns!!!\n");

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

//IStockObservable observable = new PhoneObservable();
//Console.WriteLine("Observer Design Pattern Example\n");

//INotificationObserver mobileObserver = new MobileObsever("1234567890", observable);

//INotificationObserver mobileObserver_2 = new MobileObsever("987654321", observable);

//INotificationObserver emailObserver = new EmailObserver("abcd@gmail.com", observable);

//INotificationObserver emailObserver_2 = new EmailObserver("xyz@gmail.com", observable);

//observable.RegisterObserver(mobileObserver);
//observable.RegisterObserver(mobileObserver_2);
//observable.RegisterObserver(emailObserver);
//observable.RegisterObserver(emailObserver_2);

//observable.setStockCount(10);

#endregion

#region Decorator pattern

// BasePizza farmHousewithExtraCheese = new ExtraCheeseDecorator(new FarmhousePizza());
// Console.WriteLine($"Farmhouse Pizza with Extra Cheese cost: {farmHousewithExtraCheese.cost()}, Calories : {farmHousewithExtraCheese.calories()}\n");

// BasePizza farmHousewithExtraCheeseAndMushroom = new MushroomDecorator( new ExtraCheeseDecorator(new FarmhousePizza()));
// Console.WriteLine($"Farmhouse Pizza with Extra Cheese and Mushroom cost: {farmHousewithExtraCheeseAndMushroom.cost()}," +
//     $" Calories : {farmHousewithExtraCheeseAndMushroom.calories()}\n");

// BasePizza farmHousewithDoubleCheeseAndMushroom = new MushroomDecorator(new ExtraCheeseDecorator (new ExtraCheeseDecorator(new FarmhousePizza())));
// Console.WriteLine($"Farmhouse Pizza with Double Extra Cheese and Mushroom cost: {farmHousewithDoubleCheeseAndMushroom.cost()}, " +
//     $"Calories : {farmHousewithDoubleCheeseAndMushroom.calories()}");

#endregion

#region Factory Pattern

//ShapeFactory shapeFactory = new ShapeFactory();

//IShape shape = shapeFactory.GetShapeObject("Rectangle");
//shape.Draw();

//shape = shapeFactory.GetShapeObject("Circle");
//shape.Draw();

//IShape shaper = shapeFactory.GetShapeObject(string.Empty);
//try
//{
//    shaper.Draw();
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Error: " + ex.Message);
//}

#endregion

#region Abstract Factory Pattern
//// Create a Lenovo factory
//IDeviceFactory lenovoFactory = new LenovoFactory();
//IDevice lenovoMobile = lenovoFactory.CreateMobile();
//IDevice lenovoLaptop = lenovoFactory.CreateLaptop();
//IDevice lenovoDesktop = lenovoFactory.CreateDesktop();

//lenovoMobile.GetDetails();
//lenovoLaptop.GetDetails();
//lenovoDesktop.GetDetails();

//// Create an HP factory
//IDeviceFactory hpFactory = new HPFactory();
//IDevice hpMobile = hpFactory.CreateMobile();
//IDevice hpLaptop = hpFactory.CreateLaptop();
//IDevice hpDesktop = hpFactory.CreateDesktop();

//hpMobile.GetDetails();
//hpLaptop.GetDetails();
//hpDesktop.GetDetails();

//// Create an IBM factory
//IDeviceFactory ibmFactory = new IBMFactory();
//IDevice ibmMobile = ibmFactory.CreateMobile();
//IDevice ibmLaptop = ibmFactory.CreateLaptop();
//IDevice ibmDesktop = ibmFactory.CreateDesktop();

//ibmMobile.GetDetails();
//ibmLaptop.GetDetails();
//ibmDesktop.GetDetails();

#endregion

#region Chain Of Responsibility Pattern

//Logger infoLogger = new InfoLogger();
//Logger debugLogger = new DebugLogger();
//Logger errorLogger = new ErrorLogger();

//infoLogger.SetNext(debugLogger);
//debugLogger.SetNext(errorLogger);

//// Send messages
//infoLogger.Log(LogLevel.Error, "Unable to connect to database.");
//infoLogger.Log(LogLevel.Debug, "Fetching user data...");
//infoLogger.Log(LogLevel.Info, "Application started.");

#endregion

#region Null Object Pattern

//VehicleFactory vehicleFactory = new VehicleFactory();   

//IVehicle vehicleCar = vehicleFactory.GetVehicleObject("Car");
//Console.WriteLine($"Vehicle Type: {vehicleCar.GetType().Name}, Seating Capacity: {vehicleCar.getSeatingCapacity()}, Tank Capacity: {vehicleCar.getTankCapacity()} \n");

//IVehicle vehicleBike = vehicleFactory.GetVehicleObject("Bike");
//Console.WriteLine($"Vehicle Type:  {vehicleBike.GetType().Name}, Seating Capacity: {vehicleBike.getSeatingCapacity()}, Tank Capacity: {vehicleBike.getTankCapacity()} \n");

//IVehicle vehicleTruck = vehicleFactory.GetVehicleObject("Truck");
//Console.WriteLine($"Vehicle Type:  {vehicleTruck.GetType().Name}, Seating Capacity: {vehicleTruck.getSeatingCapacity()}, Tank Capacity: {vehicleTruck.getTankCapacity()}\n");

#endregion

#region Builder design pattern

IHouseBuilder builder = new HouseBuilder();

HouseDirector director = new HouseDirector(new HouseBuilder());

 House luxuryHouse = director.BuildLuxuryHouse();
 Console.WriteLine("Luxury House: " + luxuryHouse);

House customHouse = builder
    .SetFloors(3)
    .BuildGarage(true)
    .BuildGarden(false)
    .BuildPool(true)
    .Build();

Console.WriteLine("Custom House: " + customHouse);

// Using the director

House simpleHouse = director.BuildSimpleHouse();
Console.WriteLine("Simple House: " + simpleHouse);
    





#endregion