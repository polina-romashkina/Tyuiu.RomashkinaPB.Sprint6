using Tyuiu.RomashkinaPB.Sprint6.Task3.V12.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task3.V12
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5] { { -6, -13, -1, -7, 10 }, { 14, -18, 18, 1, 11 }, { -2, -17, -15, -10, -8 }, { 19, -4, -6, -11, 8 }, { -17, 17, 14, 13, 19 } };
        public FormMain()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            int[,] result = ds.Calculate(mtrx);
            dataGridViewRes_RPB.Rows.Clear();
            dataGridViewRes_RPB.Columns.Clear();
            for (int i = 0; i < result.GetLength(1); i++)
            {
                dataGridViewRes_RPB.Columns.Add($"col{i}", (i + 1).ToString());
            }
            for (int i = 0;i < result.GetLength(0);i++)
            {
                object[] row = new object[result.GetLength(1)]; 
                for (int j = 0; j < result.GetLength(1);j++)
                {
                    row[j] = result[i,j];
                }
                dataGridViewRes_RPB.Rows.Add(row);
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int colums = mtrx.Length / rows;

            dataGridViewMatrix.ColumnCount = colums;
            dataGridViewMatrix.RowCount = rows;

            for (int i = 0; i < colums; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 125;
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < colums; j++)
                {

                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);

                }
            }
        }

        private void buttonHelp_RPB_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы АСОиУб-26-1 Ромашкина Полина Борисовна", "Сообщение", MessageBoxButtons.OK  );
        }
    }
}
