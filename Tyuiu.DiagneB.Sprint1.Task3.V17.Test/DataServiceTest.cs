using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task3.V17.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task3.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double number = 2.304;
            bool res = ds.ZeroCheck(number);
            Assert.AreEqual(true, res);
        }
    }
}
