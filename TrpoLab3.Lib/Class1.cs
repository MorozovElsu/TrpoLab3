using System;

namespace TrpoLab3.Lib;

public static class FrustumCalculator
{
    public static double CalculateVolume(double radius1, double radius2, double height)
    {
        if (!double.IsFinite(radius1) || radius1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius1));

        if (!double.IsFinite(radius2) || radius2 <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius2));

        if (!double.IsFinite(height) || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        return Math.PI * height / 3.0
            * (radius1 * radius1 + radius1 * radius2 + radius2 * radius2);
    }
}