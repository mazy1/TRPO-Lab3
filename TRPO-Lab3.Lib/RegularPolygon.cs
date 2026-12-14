namespace TRPO_Lab3.Lib;

public static class RegularPolygon
{
    public static double Area(int sides, double sideLength)
    {
        return sides * sideLength * sideLength / (4 * Math.Tan(Math.PI / sides));
    }
}
