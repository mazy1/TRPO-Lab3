using System.Globalization;
using System.Text;
using TRPO_Lab3.Lib;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Площадь правильного многоугольника");
Console.Write("Количество сторон: ");
if (!int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sides))
{
    Console.Error.WriteLine("Введите целое число сторон.");
    return 1;
}

Console.Write("Длина стороны: ");
string? input = Console.ReadLine()?.Replace(',', '.');
if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double sideLength))
{
    Console.Error.WriteLine("Введите числовую длину стороны.");
    return 1;
}

try
{
    double area = RegularPolygon.Area(sides, sideLength);
    Console.WriteLine($"Площадь: {area.ToString("G12", CultureInfo.GetCultureInfo("ru-RU"))} кв. ед.");
    return 0;
}
catch (Exception error) when (error is ArgumentOutOfRangeException or OverflowException)
{
    Console.Error.WriteLine(error is ArgumentOutOfRangeException inputError
        ? inputError.Message.Split(Environment.NewLine)[0]
        : error.Message);
    return 1;
}
