using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RomashkinaPB.Sprint6.Task2.V27.Lib
{
    public class DataService : ISprint6Task2V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] res = new double[count];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) - 2*x == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    res[index] = Math.Round((((2 * x -3) / (Math.Cos(x) -2*x)) + 5*x - Math.Sin(x)), 2);
                }
                index++;
            }
            return res;
        }
    }
}

