using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task5.V7.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            double f = 90;
            double res = ds.Calculate(f);
            double expected = 3.0;
            Assert.AreEqual(expected, res);
        }
    }
}
