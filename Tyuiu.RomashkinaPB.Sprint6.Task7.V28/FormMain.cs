using Tyuiu.RomashkinaPB.Sprint6.Task7.V28.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task7.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            
        }
        DataService ds = new DataService();

        static int rows;
        static int columns;
        static string openFilePath;

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);

            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_i = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    arrayValues[i, j] = Convert.ToInt32(line_i[j]);
                }
            }
            return arrayValues;
        }
        private void buttonOpenFile_RPB_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_RPB.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_RPB.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_RPB.ColumnCount = columns;
                dataGridViewIn_RPB.RowCount = rows;
                dataGridViewOut_RPB.ColumnCount = columns;
                dataGridViewOut_RPB.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn_RPB.Columns[i].Width = 30;
                    dataGridViewOut_RPB.Columns[i].Width = 30;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn_RPB.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_RPB.Enabled = true;
            }
        }

        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFilePath))
            {
                return;
            }

            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_RPB.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }
        }
        private void buttonHelp_RPB_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
        private void buttonSave_RPB_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix.FileName = "OutPutFileTask7V28.cvs";
            saveFileDialogMatrix.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix.ShowDialog();

            string path = saveFileDialogMatrix.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;

            if (fileExist)
            {
                File.Delete(path);

            }
            int rows = dataGridViewOut_RPB.RowCount;
            int columns = dataGridViewOut_RPB.ColumnCount;

            string str = "";

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0;c < columns; c++)
                {
                    if ( c != columns - 1)
                    {
                        str = str + dataGridViewOut_RPB.Rows[r].Cells[c].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOut_RPB.Rows[r].Cells[c].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }



        }

    }
}
