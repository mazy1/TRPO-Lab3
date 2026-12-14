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

    [TestCase(2)]
    [TestCase(0)]
    public void CountBelowThreeIsRejected(int sides)
    {
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => RegularPolygon.Area(sides, 1))!.ParamName,
            Is.EqualTo("sides"));
    }

    [TestCase(0.0)]
    [TestCase(-1.0)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void InvalidLengthIsRejected(double sideLength)
    {
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => RegularPolygon.Area(4, sideLength))!.ParamName,
            Is.EqualTo("sideLength"));
    }

    [TestCase(double.MaxValue)]
    [TestCase(double.Epsilon)]
    public void UnrepresentableAreaIsRejected(double sideLength)
    {
        Assert.Throws<OverflowException>(() => RegularPolygon.Area(4, sideLength));
    }
}
