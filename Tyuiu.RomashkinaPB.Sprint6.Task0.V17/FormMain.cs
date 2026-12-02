using Tyuiu.RomashkinaPB.Sprint6.Task0.V17.Lib;
using System;
using System.Windows.Forms;
using System.Drawing.Text;


namespace Tyuiu.RomashkinaPB.Sprint6.Task0.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDone_RPB_Click1(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_RPB.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarA_RPB.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неправильные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void labelX_RPB_Click(object sender, EventArgs e)
        {

        }

        private void textBoxVarA_RPB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '3' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
