using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task6.V13.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task6.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();

            // "abc" - ordonnée alphabétiquement
            bool res1 = ds.Calculate("abc");
            Assert.IsTrue(res1);

            // "cba" - pas ordonnée
            bool res2 = ds.Calculate("cba");
            Assert.IsFalse(res2);

            // "aabbcc" - ordonnée (égalité autorisée)
            bool res3 = ds.Calculate("aabbcc");
            Assert.IsTrue(res3);

            // "" - chaîne vide
            bool res4 = ds.Calculate("");
            Assert.IsTrue(res4);
        }
    }
}
