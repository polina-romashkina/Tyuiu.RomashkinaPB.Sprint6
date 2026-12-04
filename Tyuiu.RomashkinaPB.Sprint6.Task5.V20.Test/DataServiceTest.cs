using Tyuiu.RomashkinaPB.Sprint6.Task5.V20.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task5.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckFile()
        {
           
            string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask5V20.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }
    }
}
