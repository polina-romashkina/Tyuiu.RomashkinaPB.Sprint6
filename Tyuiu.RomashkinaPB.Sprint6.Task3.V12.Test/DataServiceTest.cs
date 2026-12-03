using Tyuiu.RomashkinaPB.Sprint6.Task3.V12.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task3.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            int[,] mtrx = new int[5, 5] { { -6, -13, -1, -7, 10 }, { 14, -18, 18, 1, 11 }, { -2, -17, -15, -10, -8 }, { 19, -4, -6, -11, 8 }, { -17, 17, 14, 13, 19 } };
            int[,] res = ds.Calculate(mtrx);
            int[,] wait = new int[5,5] { { 0, -13, -1, -7, 0 }, { 14, -18, 18, 1, 11 }, { -2, -17, -15, -10, -8 }, { 19, -4, -6, -11, 8 }, { -17, 17, 14, 13, 19 } };
            CollectionAssert.AreEqual( wait, res);
        }
    }
}
