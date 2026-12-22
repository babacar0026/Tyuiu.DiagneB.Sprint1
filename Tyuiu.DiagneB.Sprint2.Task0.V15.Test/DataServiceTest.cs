using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task0.V15.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task0.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            int x = 3105;
            int y = 275;

            bool[] res = ds.Calculate(x, y);
            bool[] expected = new bool[] { false, false, true, true, false, false };

            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }
        }
    }
}
