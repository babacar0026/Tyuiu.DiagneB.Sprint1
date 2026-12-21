using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task2.V21.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task2.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            double a = 5;
            double b = 7;
            double res = ds.Calculate(a, b);
            double expected = 35;
            Assert.AreEqual(expected, res);
        }
    }
}
