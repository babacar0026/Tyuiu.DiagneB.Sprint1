using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint1.Task6.V13.Lib;

namespace Tyuiu.DiagneB.Sprint1.Task6.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string value = "abc";
            bool res = ds.CheckWordsAlphabet(value);
            Assert.AreEqual(true, res);
        }
    }
}
