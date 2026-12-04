using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RomashkinaPB.Sprint6.Task4.V13.Lib
{
    public class DataService : ISprint6Task4V13
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double y;
            double[] valueArray;
            int len = stopValue - startValue + 1;
            valueArray = new double[len];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if ( Math.Cos(x) + 1 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    y = Math.Round((3 * x + 2 - ((2 * x - x) / (Math.Cos(x) + 1))), 2);
                    valueArray[count] = y;
                    count++;
                }
                
            }
            return valueArray;
        }
    }
}
