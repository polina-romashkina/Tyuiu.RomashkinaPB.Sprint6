namespace Tyuiu.RomashkinaPB.Sprint6.Task6.V7
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonOpenFile_RPB = new Button();
            buttonDone_RPB = new Button();
            buttonHelp_RPB = new Button();
            panel1_RPB = new Panel();
            panel_RPB = new Panel();
            groupBoxRes_RPB = new GroupBox();
            textBoxRes_RPB = new TextBox();
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            groupBoxsprint_RPB = new GroupBox();
            textBoxsprint_RPB = new TextBox();
            openFileDialogTask_RPB = new OpenFileDialog();
            toolTipTask_RPB = new ToolTip(components);
            panel1_RPB.SuspendLayout();
            panel_RPB.SuspendLayout();
            groupBoxRes_RPB.SuspendLayout();
            groupBoxTask_RPB.SuspendLayout();
            groupBoxsprint_RPB.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpenFile_RPB
            // 
            buttonOpenFile_RPB.BackColor = SystemColors.MenuHighlight;
            buttonOpenFile_RPB.Cursor = Cursors.Hand;
            buttonOpenFile_RPB.Location = new Point(12, 12);
            buttonOpenFile_RPB.Name = "buttonOpenFile_RPB";
            buttonOpenFile_RPB.Size = new Size(102, 52);
            buttonOpenFile_RPB.TabIndex = 0;
            buttonOpenFile_RPB.Text = "Открыть файл";
            toolTipTask_RPB.SetToolTip(buttonOpenFile_RPB, "Открыть файл\r\nВыберите нужный файл для обработки");
            buttonOpenFile_RPB.UseVisualStyleBackColor = false;
            buttonOpenFile_RPB.Click += buttonOpenFile_RPB_Click;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = Color.FromArgb(128, 255, 128);
            buttonDone_RPB.Cursor = Cursors.Hand;
            buttonDone_RPB.Location = new Point(120, 12);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(108, 52);
            buttonDone_RPB.TabIndex = 1;
            buttonDone_RPB.Text = "Выполнить";
            toolTipTask_RPB.SetToolTip(buttonDone_RPB, "блабла");
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.BackColor = SystemColors.ActiveCaption;
            buttonHelp_RPB.Cursor = Cursors.Help;
            buttonHelp_RPB.Location = new Point(704, 12);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(84, 52);
            buttonHelp_RPB.TabIndex = 2;
            buttonHelp_RPB.Text = "???";
            toolTipTask_RPB.SetToolTip(buttonHelp_RPB, "Сведение о практике");
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            buttonHelp_RPB.Click += buttonHelp_RPB_Click;
            // 
            // panel1_RPB
            // 
            panel1_RPB.Controls.Add(buttonOpenFile_RPB);
            panel1_RPB.Controls.Add(buttonHelp_RPB);
            panel1_RPB.Controls.Add(buttonDone_RPB);
            panel1_RPB.Dock = DockStyle.Top;
            panel1_RPB.Location = new Point(0, 0);
            panel1_RPB.Name = "panel1_RPB";
            panel1_RPB.Size = new Size(800, 70);
            panel1_RPB.TabIndex = 3;
            // 
            // panel_RPB
            // 
            panel_RPB.Controls.Add(groupBoxRes_RPB);
            panel_RPB.Controls.Add(groupBoxTask_RPB);
            panel_RPB.Controls.Add(groupBoxsprint_RPB);
            panel_RPB.Dock = DockStyle.Fill;
            panel_RPB.Location = new Point(0, 70);
            panel_RPB.Name = "panel_RPB";
            panel_RPB.Size = new Size(800, 380);
            panel_RPB.TabIndex = 4;
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(textBoxRes_RPB);
            groupBoxRes_RPB.Location = new Point(422, 119);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(366, 249);
            groupBoxRes_RPB.TabIndex = 4;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод";
            // 
            // textBoxRes_RPB
            // 
            textBoxRes_RPB.Dock = DockStyle.Fill;
            textBoxRes_RPB.Location = new Point(3, 23);
            textBoxRes_RPB.Multiline = true;
            textBoxRes_RPB.Name = "textBoxRes_RPB";
            textBoxRes_RPB.ScrollBars = ScrollBars.Vertical;
            textBoxRes_RPB.Size = new Size(360, 223);
            textBoxRes_RPB.TabIndex = 2;
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Location = new Point(12, 119);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(404, 249);
            groupBoxTask_RPB.TabIndex = 3;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Ввод";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.Dock = DockStyle.Fill;
            textBoxTask_RPB.Location = new Point(3, 23);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.ScrollBars = ScrollBars.Vertical;
            textBoxTask_RPB.Size = new Size(398, 223);
            textBoxTask_RPB.TabIndex = 1;
            // 
            // groupBoxsprint_RPB
            // 
            groupBoxsprint_RPB.Controls.Add(textBoxsprint_RPB);
            groupBoxsprint_RPB.Dock = DockStyle.Top;
            groupBoxsprint_RPB.Location = new Point(0, 0);
            groupBoxsprint_RPB.Name = "groupBoxsprint_RPB";
            groupBoxsprint_RPB.Size = new Size(800, 113);
            groupBoxsprint_RPB.TabIndex = 0;
            groupBoxsprint_RPB.TabStop = false;
            groupBoxsprint_RPB.Text = "Условие";
            // 
            // textBoxsprint_RPB
            // 
            textBoxsprint_RPB.BackColor = SystemColors.Menu;
            textBoxsprint_RPB.Dock = DockStyle.Fill;
            textBoxsprint_RPB.Location = new Point(3, 23);
            textBoxsprint_RPB.Multiline = true;
            textBoxsprint_RPB.Name = "textBoxsprint_RPB";
            textBoxsprint_RPB.Size = new Size(794, 87);
            textBoxsprint_RPB.TabIndex = 0;
            textBoxsprint_RPB.Text = resources.GetString("textBoxsprint_RPB.Text");
            // 
            // openFileDialogTask_RPB
            // 
            openFileDialogTask_RPB.FileName = "openFileDialog1";
            // 
            // toolTipTask_RPB
            // 
            toolTipTask_RPB.ToolTipIcon = ToolTipIcon.Info;
            toolTipTask_RPB.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel_RPB);
            Controls.Add(panel1_RPB);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 7 | Ромашкина П. Б.";
            panel1_RPB.ResumeLayout(false);
            panel_RPB.ResumeLayout(false);
            groupBoxRes_RPB.ResumeLayout(false);
            groupBoxRes_RPB.PerformLayout();
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            groupBoxsprint_RPB.ResumeLayout(false);
            groupBoxsprint_RPB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_RPB;
        private Button buttonDone_RPB;
        private Button buttonHelp_RPB;
        private Panel panel1_RPB;
        private Panel panel_RPB;
        private GroupBox groupBoxsprint_RPB;
        private TextBox textBoxsprint_RPB;
        private GroupBox groupBoxRes_RPB;
        private TextBox textBoxRes_RPB;
        private GroupBox groupBoxTask_RPB;
        private TextBox textBoxTask_RPB;
        private ToolTip toolTipTask_RPB;
        private OpenFileDialog openFileDialogTask_RPB;
    }
}
