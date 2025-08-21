public class House
{
    public int Floors { get; set; }
    public bool HasGarage { get; set; }
    public bool HasGarden { get; set; }
    public bool HasPool { get; set; }
    public int Rooms { get; set; }
    public int Area { get; set; } 

    public override string ToString()
    {
        return $"House with {Floors} floor(s), " +
               $"Garage: {HasGarage}, Garden: {HasGarden}, Pool: {HasPool} , Rooms: {Rooms}, area: {Area} sqm";
    }
}