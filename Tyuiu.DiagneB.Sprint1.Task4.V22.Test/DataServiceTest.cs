using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task4.V22.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task4.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            double x = 4;
            double y = 2;
            double res = ds.Calculate(x, y);
            double expected = Math.Round(Math.Sqrt(4 * 2) / (1 + Math.Pow(4 + 2 * 2, 2)), 3);
            Assert.AreEqual(expected, res);
        }
    }
}
