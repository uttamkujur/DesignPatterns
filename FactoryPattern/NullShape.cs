namespace   DesignPattern.FactoryPattern
{
    public class NullShape : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Null Shape drawn"); // Do nothing, as this is a null object
        }
    }
}