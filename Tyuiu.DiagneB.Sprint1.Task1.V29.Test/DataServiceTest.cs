using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task1.V29.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task1.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double a = 1;
            double b = 2;
            double c = 3;
            var res = ds.Calculate(a, b, c);
            Assert.AreEqual(1, res);
        }
    }
}
