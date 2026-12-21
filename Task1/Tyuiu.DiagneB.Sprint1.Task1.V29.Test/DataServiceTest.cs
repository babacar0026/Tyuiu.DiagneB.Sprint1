using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task1.V29.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task1.V29.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedCalculateValid_PositiveNumbers()
    {
        DataService service = new DataService();

        double a = 2;
        double b = 3;
        double c = 4;

        double expected = 2 * 3 * 4 / (2 + 3 + 4);
        double actual = service.Calculate(a, b, c);

        Assert.AreEqual(expected, actual, 1e-10);
    }

    [TestMethod]
    public void CheckedCalculateValid_NegativeNumbers()
    {
        DataService service = new DataService();

        double a = -1;
        double b = -2;
        double c = -3;

        double expected = (-1) * (-2) * (-3) / ((-1) + (-2) + (-3));
        double actual = service.Calculate(a, b, c);

        Assert.AreEqual(expected, actual, 1e-10);
    }

    [TestMethod]
    public void CheckedCalculateValid_MixedNumbers()
    {
        DataService service = new DataService();

        double a = 1;
        double b = -2;
        double c = 3;

        double expected = 1 * (-2) * 3 / (1 + (-2) + 3);
        double actual = service.Calculate(a, b, c);

        Assert.AreEqual(expected, actual, 1e-10);
    }

    [TestMethod]
    public void CheckedCalculateValid_ZeroResult()
    {
        DataService service = new DataService();

        double a = 0;
        double b = 5;
        double c = 7;

        double expected = 0 * 5 * 7 / (0 + 5 + 7);
        double actual = service.Calculate(a, b, c);

        Assert.AreEqual(expected, actual, 1e-10);
    }
}
