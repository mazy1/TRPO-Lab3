namespace TRPO_Lab3.Lib;

public static class RegularPolygon
{
    public static double Area(int sides, double sideLength)
    {
        if (sides < 3)
            throw new ArgumentOutOfRangeException(nameof(sides), "Многоугольник должен иметь хотя бы три стороны.");

        if (!double.IsFinite(sideLength) || sideLength <= 0)
            throw new ArgumentOutOfRangeException(nameof(sideLength), "Длина стороны должна быть конечной и больше нуля.");

        double scale = sides / (4 * Math.Tan(Math.PI / sides));
        double area = (scale * sideLength) * sideLength;
        if (!double.IsFinite(area) || area == 0)
            throw new OverflowException("Площадь выходит за диапазон представления числа.");

        return area;
    }
}
