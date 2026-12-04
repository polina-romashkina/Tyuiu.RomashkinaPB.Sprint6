using Tyuiu.RomashkinaPB.Sprint6.Task6.V7.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task6.V7
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_RPB_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_RPB.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_RPB.FileName;
                textBoxTask_RPB.Text = File.ReadAllText(openFilePath);
                groupBoxRes_RPB.Text = groupBoxRes_RPB.Text + " " + openFileDialogTask_RPB.FileName;
                buttonDone_RPB.Enabled = true;
            }
        }
        string openFilePath;
        private void buttonDone_RPB_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(openFilePath) && File.Exists(openFilePath))
            {
                textBoxRes_RPB.Text = ds.CollectTextFromFile(openFilePath);
            }
            else
            {
                MessageBox.Show("Сначала выберите корректный файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonHelp_RPB_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
