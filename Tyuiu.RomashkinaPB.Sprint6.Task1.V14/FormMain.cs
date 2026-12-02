using Tyuiu.RomashkinaPB.Sprint6.Task1.V14.Lib;
using System;
using System.Windows.Forms;
using System.Drawing;
using System.Text;



namespace Tyuiu.RomashkinaPB.Sprint6.Task1.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_RPB.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_RPB.Text);
                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxRes_RPB.Text = "";
                textBoxRes_RPB.AppendText("+-----------+-----------+" + Environment.NewLine);
                textBoxRes_RPB.AppendText("|   X       +  f(x)     |" + Environment.NewLine);
                textBoxRes_RPB.AppendText("+-----------+-----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|  {0,5:d}    |  {1,5:f2}    |", startStep, valueArray[i]);
                    textBoxRes_RPB.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxRes_RPB.AppendText("+-----------+-----------+" + Environment.NewLine);
            
                }

                
            catch (Exception ex) 
            {
                MessageBox.Show( "Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
