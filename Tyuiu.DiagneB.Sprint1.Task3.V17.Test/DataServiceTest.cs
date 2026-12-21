using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task3.V17.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task3.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();

            // 3.14059 -> premiers 3 décimaux: 1, 4, 0 -> contient 0
            bool res1 = ds.Calculate(3.14059);
            Assert.IsTrue(res1);

            // 3.14159 -> premiers 3 décimaux: 1, 4, 1 -> pas de 0
            bool res2 = ds.Calculate(3.14159);
            Assert.IsFalse(res2);

            // 0.001 -> premiers 3 décimaux: 0, 0, 1 -> contient 0
            bool res3 = ds.Calculate(0.001);
            Assert.IsTrue(res3);

            // 5.5 -> pas assez de décimaux
            bool res4 = ds.Calculate(5.5);
            Assert.IsFalse(res4);
        }
    }
}
