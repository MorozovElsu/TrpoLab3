using System;
using System.ComponentModel;
using System.Globalization;
using TrpoLab3.Lib;

namespace TrpoLab4.WpfApp;

public sealed class FrustumViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private string first = "5", second = "2", height = "8";
    public string First { get => first; set => Update(ref first, value, nameof(First)); }
    public string Second { get => second; set => Update(ref second, value, nameof(Second)); }
    public string Height { get => height; set => Update(ref height, value, nameof(Height)); }

    private void Update(ref string field, string value, string name)
    {
        if (field == value) return;
        field = value;
        foreach (var property in new[] { name, name + "Error", nameof(Volume) })
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }

    private static string Validate(string text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return "Введите размер.";
        if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out value) || !double.IsFinite(value))
            return "Введите конечное число.";
        return value > 0 ? "" : "Размер должен быть больше нуля.";
    }

    public string FirstError => Validate(First, out _);
    public string SecondError => Validate(Second, out _);
    public string HeightError => Validate(Height, out _);
    public string Volume
    {
        get
        {
            if (Validate(First, out var r1) != "" || Validate(Second, out var r2) != ""
                || Validate(Height, out var h) != "") return "—";
            double volume = FrustumCalculator.CalculateVolume(r1, r2, h);
            return double.IsFinite(volume) ? volume.ToString("F4", Russian) : "Вне диапазона";
        }
    }
}
