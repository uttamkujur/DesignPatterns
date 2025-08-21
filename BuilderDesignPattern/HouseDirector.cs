public class HouseDirector
{
    private readonly IHouseBuilder _builder;

    public HouseDirector(IHouseBuilder builder)
    {
        _builder = builder;
    }

    public House BuildLuxuryHouse()
    {
        return _builder
            .SetFloors(2)
            .BuildGarage(true)
            .BuildGarden(true)
            .BuildPool(true)
            .Area(250)
            .Rooms(50)
            .Build();
    }

    public House BuildSimpleHouse()
    {
        return _builder
            .SetFloors(1)
            .BuildGarage(false)
            .BuildGarden(true)
            .BuildPool(false)
            .Build();
    }
}
