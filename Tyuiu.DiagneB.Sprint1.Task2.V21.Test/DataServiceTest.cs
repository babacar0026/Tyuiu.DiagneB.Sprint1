using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task2.V21.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task2.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int value = 4;
            int valueTwo = 5;
            var res = ds.CalculateRectangleSquare(value, valueTwo);
            Assert.AreEqual(20, res);
        }
    }
}
