using TRPO_Lab3.Lib;

namespace TRPO_Lab3.Tests;

public class RegularPolygonTests
{
    [Test]
    public void SquareWithSideFiveHasAreaTwentyFive()
    {
        Assert.That(RegularPolygon.Area(4, 5), Is.EqualTo(25).Within(1e-12));
    }

    [Test]
    public void EquilateralTriangleWithSideTwoHasAreaSqrtThree()
    {
        Assert.That(RegularPolygon.Area(3, 2), Is.EqualTo(Math.Sqrt(3)).Within(1e-12));
    }

    [Test]
    public void HexagonWithSideTwoHasAreaSixSqrtThree()
    {
        Assert.That(RegularPolygon.Area(6, 2), Is.EqualTo(6 * Math.Sqrt(3)).Within(1e-12));
    }
}
