using Tyuiu.RomashkinaPB.Sprint6.Task6.V7.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task6.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask6V7.txt");
            
                          
        string res = ds.CollectTextFromFile(path);
            string wait =  "cHshl" + Environment.NewLine +
                             "fGf" + Environment.NewLine +
                             "bBYQQ" + Environment.NewLine + 
                             "pmYGtO" + Environment.NewLine +
                             "xakZKciG" + Environment.NewLine  ;
            Assert.AreEqual(wait, res);
        }
    }
}
