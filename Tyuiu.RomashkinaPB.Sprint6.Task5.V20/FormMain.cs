using Tyuiu.RomashkinaPB.Sprint6.Task5.V20.Lib;
using System.IO;
using System;

namespace Tyuiu.RomashkinaPB.Sprint6.Task5.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:/DataSprint6/InPutDataFileTask5V20.txt";
        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы АСОиУб-26-1 Ромашкина Полина Борисовна", "Сообщение", MessageBoxButtons.OK);
        }

        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            dataGridViewRes_RPB.ColumnCount = 2;
            dataGridViewRes_RPB.Columns[0].Width = 20;
            dataGridViewRes_RPB.Columns[1].Width = 50;
            this.chartForm_RPB.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartForm_RPB.ChartAreas[0].AxisY.Title = "Ось Y";
            chartForm_RPB.Series[0].Points.Clear();
            double [] numsMass = new double [ds.len];

            numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewRes_RPB.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartForm_RPB.Series[0].Points.AddXY(i, numsMass[i])    ;

            }
        }
        private void buttonOpen_RPB_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }
    }
}
