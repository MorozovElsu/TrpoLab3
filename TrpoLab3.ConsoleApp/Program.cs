using System;
using System.Globalization;
using TrpoLab3.Lib;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Расчёт объёма усечённого конуса");

double? radius1 = ReadDimension("Первый радиус");
if (radius1 is null) return;

double? radius2 = ReadDimension("Второй радиус");
if (radius2 is null) return;

double? height = ReadDimension("Высота");
if (height is null) return;

double volume = FrustumCalculator.CalculateVolume(
    radius1.Value, radius2.Value, height.Value);

Console.WriteLine($"Объём усечённого конуса: {volume:F4}");

static double? ReadDimension(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        string? input = Console.ReadLine();
        if (input is null) return null;

        if (double.TryParse(input.Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out double value)
            && double.IsFinite(value) && value > 0)
        {
            return value;
        }

        Console.WriteLine("Введите положительное число, например 3 или 2,5.");
    }
}