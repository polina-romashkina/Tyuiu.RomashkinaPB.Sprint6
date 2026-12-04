using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RomashkinaPB.Sprint6.Task6.V7.Lib
{
    public class DataService : ISprint6Task6V7
    {
        public string CollectTextFromFile(string path)
        {
            string resstr = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length >= 3)
                    {
                        resstr += words[2] + Environment.NewLine;
                    }
                }

            }
            return resstr;
        }
    }
}
