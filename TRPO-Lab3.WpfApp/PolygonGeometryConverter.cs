using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace TRPO_Lab3.WpfApp;

public sealed class PolygonGeometryConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not int sides || sides < 3)
            return Geometry.Empty;

        const double centerX = 140, centerY = 114, radius = 92;
        int vertices = Math.Min(sides, 120);
        var polygon = new StreamGeometry();
        using (var context = polygon.Open())
        {
            context.BeginFigure(Vertex(0), isFilled: true, isClosed: true);
            for (int i = 1; i < vertices; i++)
                context.LineTo(Vertex(i), isStroked: true, isSmoothJoin: false);
        }
        polygon.Freeze();
        return polygon;

        Point Vertex(int index)
        {
            double angle = 2 * Math.PI * index / vertices - Math.PI / 2;
            return new Point(centerX + radius * Math.Cos(angle), centerY + radius * Math.Sin(angle));
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
