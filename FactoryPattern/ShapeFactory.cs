namespace DesignPattern.FactoryPattern
{
    public class ShapeFactory
    {
        public IShape GetShapeObject(string shapeType)
        {
            if (shapeType == null)
            {
                return new Circle();
            }
            if (shapeType.Equals("CIRCLE", StringComparison.OrdinalIgnoreCase))
            {
                return new Circle();
            }
            else if (shapeType.Equals("RECTANGLE", StringComparison.OrdinalIgnoreCase))
            {
                return new Rectangle();
            }
            return new NullShape();
        }
    }
}
