using Tyuiu.RomashkinaPB.Sprint6.Task2.V27.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task2.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startvalue = -5;
            int stopvalue = 5;
            double[] res = ds.GetMassFunction(startvalue, stopvalue);
            double[] wait = { -27.22, -22.25, -16.66, -11.04, -6.13, -3.00, 4.84, 8.86, 14.43, 20.18, 25.24 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
