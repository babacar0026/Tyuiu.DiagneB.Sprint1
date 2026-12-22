using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task7.V12.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task7.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            double x = 2;
            double y = 3;
            double res = ds.Calculate(x, y);
            double expected = Math.Round(Math.Pow(2 + 1.0 / 2 - 1, 2) + 18 * 2 * Math.Pow(3, 2), 3);
            Assert.AreEqual(expected, res);
        }
    }
}
