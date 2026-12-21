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
            int a = 5;
            int b = 7;
            int res = ds.Calculate(a, b);
            int expected = 35;
            Assert.AreEqual(expected, res);
        }
    }
}
