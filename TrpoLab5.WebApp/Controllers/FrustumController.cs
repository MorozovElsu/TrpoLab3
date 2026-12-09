using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using TrpoLab3.Lib;
using TrpoLab5.WebApp.Models;

namespace TrpoLab5.WebApp.Controllers;

public sealed class FrustumController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new FrustumForm { First = "5", Second = "2", Height = "8" });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index([Bind("First,Second,Height")] FrustumForm form)
    {
        double first = ReadDimension(form.First, nameof(form.First));
        double second = ReadDimension(form.Second, nameof(form.Second));
        double height = ReadDimension(form.Height, nameof(form.Height));
        if (ModelState.IsValid)
        {
            double volume = FrustumCalculator.CalculateVolume(first, second, height);
            if (double.IsFinite(volume) && volume > 0)
                form.Volume = volume.ToString(volume < 0.00005 || volume >= 1e15 ? "G6" : "F4",
                    CultureInfo.GetCultureInfo("ru-RU"));
            else
                ModelState.AddModelError("", "Результат выходит за диапазон вычислений.");
        }
        return View(form);
    }

    private double ReadDimension(string? input, string field)
    {
        var normalized = input?.Trim().Replace(',', '.');
        if (double.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out double value) && double.IsFinite(value) && value > 0)
            return value;
        ModelState.AddModelError(field, string.IsNullOrWhiteSpace(input)
            ? "Введите размер." : "Введите положительное число, например 2,5.");
        return 0;
    }
}
