using System;

namespace TrpoLab3.Lib;

public static class FrustumCalculator
{
    public static double CalculateVolume(double radius1, double radius2, double height)
    {
        return Math.PI * height / 3.0
            * (radius1 * radius1 + radius1 * radius2 + radius2 * radius2);
    }
}