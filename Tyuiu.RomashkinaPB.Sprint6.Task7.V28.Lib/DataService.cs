using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Linq;

namespace Tyuiu.RomashkinaPB.Sprint6.Task7.V28.Lib
{
    public class DataService : ISprint6Task7V28
    {
        public int[,] GetMatrix(string path)
        {
            char[] separators = { ';', ',', '\t' };

            string[] lines = File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            int rows = lines.Length;
            int columns = lines[0].Split(separators, StringSplitOptions.RemoveEmptyEntries).Length;
            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < columns; j++)
                {
                    int value = int.Parse(parts[j].Trim());

                    if (i == 6 && value != 13)
                    {
                        value = 0;
                    }

                    matrix[i, j] = value;
                }
            }

            return matrix;
        }
    }
}
