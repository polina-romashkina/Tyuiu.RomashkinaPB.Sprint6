using Tyuiu.RomashkinaPB.Sprint6.Task4.V13.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task4.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;
            double[] res = ds.GetMassFunction(startValue, stopValue);
            double[] wait = {-9.1, 1.55, 292.78, -0.57, -0.35, 2, 4.35, 4.57, -288.78, 2.45, 13.1};
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
