using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using TRPO_Lab3.Lib;
using TRPO_Lab3.MvcApp.Models;

namespace TRPO_Lab3.MvcApp.Controllers;

[Route("/")]
public sealed class PolygonController : Controller
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    [HttpGet]
    public IActionResult Index() => View(new PolygonViewModel
    {
        Sides = "6",
        SideLength = "2",
        PreviewSides = 6
    });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index([FromForm] PolygonViewModel model)
    {
        if (int.TryParse(model.Sides, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sides) && sides >= 3)
            model.PreviewSides = sides;
        else
            ModelState.AddModelError(nameof(model.Sides), "Введите целое число от 3 до 2 147 483 647.");

        string? normalized = model.SideLength?.Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double sideLength)
            || !double.IsFinite(sideLength) || sideLength <= 0)
            ModelState.AddModelError(nameof(model.SideLength), "Введите положительную конечную длину.");

        if (ModelState.IsValid)
        {
            try
            {
                model.Area = RegularPolygon.Area(sides, sideLength).ToString("G12", Russian);
            }
            catch (OverflowException)
            {
                ModelState.AddModelError(nameof(model.SideLength), "Площадь выходит за диапазон представления числа.");
            }
        }

        return View(model);
    }
}
