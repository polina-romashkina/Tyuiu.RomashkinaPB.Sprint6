using Tyuiu.RomashkinaPB.Sprint6.Task2.V27.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task2.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_RPB.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_RPB.Text);
                
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                
                
                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridView1.Rows.Add(new object[] { startStep, valueArray[i]});
                    startStep++;
                }

                

            }


            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}
//(Convert.ToString(startStep), Convert.ToString(valueArray[i]));