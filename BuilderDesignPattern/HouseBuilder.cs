public class HouseBuilder : IHouseBuilder
{
    private House _house = new House();

    public IHouseBuilder SetFloors(int floors)
    {
        _house.Floors = floors;
        return this;
    }

    public IHouseBuilder BuildGarage(bool hasGarage)
    {
        _house.HasGarage = hasGarage;
        return this;
    }

    public IHouseBuilder BuildGarden(bool hasGarden)
    {
        _house.HasGarden = hasGarden;
        return this;
    }

    public IHouseBuilder BuildPool(bool hasPool)
    {
        _house.HasPool = hasPool;
        return this;
    }

    public IHouseBuilder Area(int area)
    {
        _house.Area = area;
        return this;
    }

    public IHouseBuilder Rooms(int rooms)
    {
        _house.Rooms = rooms;
        return this;
    }

    public House Build()
    {
        return _house;
    }
}