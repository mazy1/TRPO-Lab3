using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using TRPO_Lab3.Lib;

namespace TRPO_Lab3.WpfApp;

public sealed class PolygonViewModel : INotifyPropertyChanged, IDataErrorInfo
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private string sidesInput = "6";
    private string sideLengthInput = "2";

    public PolygonViewModel() => Recalculate();

    public event PropertyChangedEventHandler? PropertyChanged;

    public string SidesInput
    {
        get => sidesInput;
        set => UpdateInput(ref sidesInput, value);
    }

    public string SideLengthInput
    {
        get => sideLengthInput;
        set => UpdateInput(ref sideLengthInput, value);
    }

    public int PreviewSides { get; private set; }
    public string AreaText { get; private set; } = "—";
    public string SidesError { get; private set; } = "";
    public string SideLengthError { get; private set; } = "";
    public string StatusText { get; private set; } = "";
    public string Error => string.IsNullOrEmpty(SidesError) ? SideLengthError : SidesError;

    public string this[string columnName] => columnName switch
    {
        nameof(SidesInput) => SidesError,
        nameof(SideLengthInput) => SideLengthError,
        _ => ""
    };

    private void UpdateInput(ref string field, string value, [CallerMemberName] string? property = null)
    {
        if (field == value)
            return;

        field = value;
        Recalculate();
        OnChanged(property);
        OnChanged(nameof(Error));
        OnChanged("Item[]");
    }

    private void Recalculate()
    {
        bool validSides = int.TryParse(sidesInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sides)
            && sides >= 3;
        bool validLength = double.TryParse(sideLengthInput.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double sideLength) && double.IsFinite(sideLength) && sideLength > 0;

        SidesError = validSides ? "" : "Введите целое число от 3 до 2 147 483 647.";
        SideLengthError = validLength ? "" : "Введите положительное конечное число.";
        PreviewSides = validSides ? sides : 0;
        AreaText = "—";
        StatusText = "Исправьте ввод, чтобы увидеть площадь.";
        if (validSides && validLength)
        {
            try
            {
                AreaText = RegularPolygon.Area(sides, sideLength).ToString("G12", Russian);
                StatusText = "Результат обновляется при вводе.";
            }
            catch (OverflowException)
            {
                StatusText = "Площадь выходит за диапазон представления числа.";
            }
        }

        OnChanged(nameof(SidesError));
        OnChanged(nameof(SideLengthError));
        OnChanged(nameof(PreviewSides));
        OnChanged(nameof(AreaText));
        OnChanged(nameof(StatusText));
    }

    private void OnChanged(string? property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
