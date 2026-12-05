using Tyuiu.RomashkinaPB.Sprint6.Task7.V28.Lib;


namespace Tyuiu.RomashkinaPB.Sprint6.Task7.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string csvContent =
                "12;7;0;-9;4;5;7;-10;-12;-5\n" +
                "10;16;2;-9;-7;5;-14;-9;-9;2\n" +
                "17;-9;20;-19;-14;-12;12;-19;-9;-13\n" +
                "19;6;-16;-15;3;20;5;-1;-17;8\n" +
                "-12;17;18;8;-16;-20;-3;-18;16;16\n" +
                "13;-6;-9;3;20;-5;6;16;-2;-7\n" +
                "19;-3;8;-17;7;1;13;-7;17;0\n" +
                "-8;6;-16;-5;-16;-8;-20;-16;9;-1\n" +
                "3;8;-13;-19;11;20;14;-13;0;16\n" +
                "6;3;7;7;5;-6;-18;-14;-13;13";

            
            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, csvContent);

            try
            {
                
                DataService ds = new DataService();
                int[,] actual = ds.GetMatrix(tempPath);

               
                int[,] expected =
                {
                    { 12, 7, 0, -9, 4, 5, 7, -10, -12, -5 },
                    { 10, 16, 2, -9, -7, 5, -14, -9, -9, 2 },
                    { 17, -9, 20, -19, -14, -12, 12, -19, -9, -13 },
                    { 19, 6, -16, -15, 3, 20, 5, -1, -17, 8 },
                    { -12, 17, 18, 8, -16, -20, -3, -18, 16, 16 },
                    { 13, -6, -9, 3, 20, -5, 6, 16, -2, -7 },
                    { 0, 0, 0, 0, 0, 0, 13, 0, 0, 0 },
                    { -8, 6, -16, -5, -16, -8, -20, -16, 9, -1 },
                    { 3, 8, -13, -19, 11, 20, 14, -13, 0, 16 },
                    { 6, 3, 7, 7, 5, -6, -18, -14, -13, 13 }
                };

                
                Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
                Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

                for (int i = 0; i < expected.GetLength(0); i++)
                {
                    for (int j = 0; j < expected.GetLength(1); j++)
                    {
                        Assert.AreEqual(expected[i, j], actual[i, j], $"Несовпадение в ячейке [{i}, {j}]");
                    }
                }
            }
            finally
            {
                
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }
    }
}
