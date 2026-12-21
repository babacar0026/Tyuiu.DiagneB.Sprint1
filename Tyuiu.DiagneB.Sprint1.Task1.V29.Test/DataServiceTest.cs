using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task1.V29.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task1.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            double a = 2;
            double b = 3;
            double c = 4;
            double res = ds.Calculate(a, b, c);
            double expected = 2 * 3 * 4 / (2 + 3 + 4);
            Assert.AreEqual(expected, res);
        }
    }
}
