public interface IHouseBuilder
{
    IHouseBuilder SetFloors(int floors);
    IHouseBuilder BuildGarage(bool hasGarage);
    IHouseBuilder BuildGarden(bool hasGarden);
    IHouseBuilder BuildPool(bool hasPool);
    IHouseBuilder Area(int area);
    IHouseBuilder Rooms(int rooms);
    House Build();
}
