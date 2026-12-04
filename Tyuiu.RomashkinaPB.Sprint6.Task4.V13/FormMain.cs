using Tyuiu.RomashkinaPB.Sprint6.Task4.V13.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task4.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы АСОиУб-26-1 Ромашкина Полина Борисовна", "Сообщение", MessageBoxButtons.OK);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSave_RPB_Click(object sender, EventArgs e)
        {
           try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V13.txt";
                File.WriteAllText(path, textBoxRes_RPB.Text);

                DialogResult dialogResult = MessageBox.Show("Файл" + path + "сохранен успешно!\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            
            }
            
            catch
            {
                MessageBox.Show("Сбой при сохранении данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_RPB.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_RPB.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_RPB.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_RPB.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxRes_RPB.Text = "";

                chartFunction_RPB.Series[0].Points.Clear();
                chartFunction_RPB.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                for (int i = 0; i < len; i++)
                {

                    this.chartFunction_RPB.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxRes_RPB.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
