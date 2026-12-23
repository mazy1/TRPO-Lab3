using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TRPO_Lab3.MvcApp.Models;

public sealed class PolygonViewModel
{
    public string? Sides { get; set; }
    public string? SideLength { get; set; }

    [BindNever] public int? PreviewSides { get; set; }
    [BindNever] public string? Area { get; set; }
}
