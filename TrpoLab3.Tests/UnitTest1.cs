using System;
using NUnit.Framework;
using TrpoLab3.Lib;

namespace TrpoLab3.Tests;

public class FrustumCalculatorTests
{
    [TestCase(3.0, 1.0, 6.0, 26.0)]
    [TestCase(4.0, 2.0, 3.0, 28.0)]
    [TestCase(2.5, 1.0, 2.0, 6.5)]
    public void CalculateVolume_ReturnsExpectedVolume(
        double radius1, double radius2, double height, double expectedPiFactor)
    {
        double expected = expectedPiFactor * Math.PI;
        double actual = FrustumCalculator.CalculateVolume(radius1, radius2, height);

        Assert.That(actual, Is.EqualTo(expected).Within(1e-10));
    }
}