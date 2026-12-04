namespace Tyuiu.RomashkinaPB.Sprint6.Task4.V13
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            panelVvod_RPB = new Panel();
            groupBoxVvod_RPB = new GroupBox();
            textBoxEnd_RPB = new TextBox();
            textBoxStart_RPB = new TextBox();
            labelEnd_RPB = new Label();
            labelStart_RPB = new Label();
            buttonDone_RPB = new Button();
            buttonSave_RPB = new Button();
            buttonHelp_RPB = new Button();
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            panelTask_RPB = new Panel();
            groupBoxRes_RPB = new GroupBox();
            textBoxRes_RPB = new TextBox();
            panelName_RPB = new Panel();
            chartFunction_RPB = new System.Windows.Forms.DataVisualization.Charting.Chart();
            splitter_RPB = new Splitter();
            panelVvod_RPB.SuspendLayout();
            groupBoxVvod_RPB.SuspendLayout();
            groupBoxTask_RPB.SuspendLayout();
            panelTask_RPB.SuspendLayout();
            groupBoxRes_RPB.SuspendLayout();
            panelName_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_RPB).BeginInit();
            SuspendLayout();
            // 
            // panelVvod_RPB
            // 
            panelVvod_RPB.BackColor = SystemColors.Control;
            panelVvod_RPB.Controls.Add(groupBoxVvod_RPB);
            panelVvod_RPB.Controls.Add(buttonDone_RPB);
            panelVvod_RPB.Controls.Add(buttonSave_RPB);
            panelVvod_RPB.Controls.Add(buttonHelp_RPB);
            panelVvod_RPB.Controls.Add(groupBoxTask_RPB);
            panelVvod_RPB.Dock = DockStyle.Top;
            panelVvod_RPB.Location = new Point(0, 0);
            panelVvod_RPB.Name = "panelVvod_RPB";
            panelVvod_RPB.Size = new Size(782, 107);
            panelVvod_RPB.TabIndex = 0;
            // 
            // groupBoxVvod_RPB
            // 
            groupBoxVvod_RPB.Controls.Add(textBoxEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(textBoxStart_RPB);
            groupBoxVvod_RPB.Controls.Add(labelEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(labelStart_RPB);
            groupBoxVvod_RPB.Location = new Point(310, 28);
            groupBoxVvod_RPB.Name = "groupBoxVvod_RPB";
            groupBoxVvod_RPB.Size = new Size(199, 71);
            groupBoxVvod_RPB.TabIndex = 4;
            groupBoxVvod_RPB.TabStop = false;
            groupBoxVvod_RPB.Text = "Ввод данных:";
            // 
            // textBoxEnd_RPB
            // 
            textBoxEnd_RPB.Location = new Point(110, 38);
            textBoxEnd_RPB.Name = "textBoxEnd_RPB";
            textBoxEnd_RPB.Size = new Size(83, 27);
            textBoxEnd_RPB.TabIndex = 1;
            // 
            // textBoxStart_RPB
            // 
            textBoxStart_RPB.Location = new Point(6, 38);
            textBoxStart_RPB.Name = "textBoxStart_RPB";
            textBoxStart_RPB.Size = new Size(87, 27);
            textBoxStart_RPB.TabIndex = 1;
            // 
            // labelEnd_RPB
            // 
            labelEnd_RPB.AutoSize = true;
            labelEnd_RPB.Location = new Point(100, 19);
            labelEnd_RPB.Name = "labelEnd_RPB";
            labelEnd_RPB.Size = new Size(91, 20);
            labelEnd_RPB.TabIndex = 0;
            labelEnd_RPB.Text = "Конец шага";
            // 
            // labelStart_RPB
            // 
            labelStart_RPB.AutoSize = true;
            labelStart_RPB.Location = new Point(8, 19);
            labelStart_RPB.Name = "labelStart_RPB";
            labelStart_RPB.Size = new Size(85, 20);
            labelStart_RPB.TabIndex = 0;
            labelStart_RPB.Text = "Старт шага";
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = Color.Navy;
            buttonDone_RPB.Location = new Point(515, 28);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(83, 71);
            buttonDone_RPB.TabIndex = 3;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // buttonSave_RPB
            // 
            buttonSave_RPB.BackColor = Color.FromArgb(128, 255, 128);
            buttonSave_RPB.Location = new Point(604, 28);
            buttonSave_RPB.Name = "buttonSave_RPB";
            buttonSave_RPB.Size = new Size(82, 71);
            buttonSave_RPB.TabIndex = 2;
            buttonSave_RPB.Text = "Сохранить";
            buttonSave_RPB.UseVisualStyleBackColor = false;
            buttonSave_RPB.Click += buttonSave_RPB_Click;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_RPB.BackColor = SystemColors.ActiveCaption;
            buttonHelp_RPB.Location = new Point(692, 28);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(78, 71);
            buttonHelp_RPB.TabIndex = 1;
            buttonHelp_RPB.Text = "Справка";
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            buttonHelp_RPB.Click += button1_Click;
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Location = new Point(7, 12);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(297, 89);
            groupBoxTask_RPB.TabIndex = 0;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Условие:";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.Dock = DockStyle.Fill;
            textBoxTask_RPB.Location = new Point(3, 23);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.ReadOnly = true;
            textBoxTask_RPB.ScrollBars = ScrollBars.Vertical;
            textBoxTask_RPB.Size = new Size(291, 63);
            textBoxTask_RPB.TabIndex = 1;
            textBoxTask_RPB.Text = resources.GetString("textBoxTask_RPB.Text");
            textBoxTask_RPB.TextChanged += textBox2_TextChanged;
            // 
            // panelTask_RPB
            // 
            panelTask_RPB.BackColor = SystemColors.ControlDarkDark;
            panelTask_RPB.Controls.Add(groupBoxRes_RPB);
            panelTask_RPB.Dock = DockStyle.Left;
            panelTask_RPB.Location = new Point(0, 107);
            panelTask_RPB.Name = "panelTask_RPB";
            panelTask_RPB.Padding = new Padding(1);
            panelTask_RPB.Size = new Size(254, 296);
            panelTask_RPB.TabIndex = 0;
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.BackColor = SystemColors.Control;
            groupBoxRes_RPB.Controls.Add(textBoxRes_RPB);
            groupBoxRes_RPB.Dock = DockStyle.Fill;
            groupBoxRes_RPB.Location = new Point(1, 1);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(252, 294);
            groupBoxRes_RPB.TabIndex = 0;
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
            textBoxRes_RPB.Size = new Size(246, 268);
            textBoxRes_RPB.TabIndex = 0;
            // 
            // panelName_RPB
            // 
            panelName_RPB.BackColor = SystemColors.Control;
            panelName_RPB.Controls.Add(chartFunction_RPB);
            panelName_RPB.Dock = DockStyle.Fill;
            panelName_RPB.Location = new Point(254, 107);
            panelName_RPB.Name = "panelName_RPB";
            panelName_RPB.Size = new Size(528, 296);
            panelName_RPB.TabIndex = 0;
            // 
            // chartFunction_RPB
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_RPB.ChartAreas.Add(chartArea1);
            chartFunction_RPB.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartFunction_RPB.Legends.Add(legend1);
            chartFunction_RPB.Location = new Point(0, 0);
            chartFunction_RPB.Name = "chartFunction_RPB";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_RPB.Series.Add(series1);
            chartFunction_RPB.Size = new Size(528, 296);
            chartFunction_RPB.TabIndex = 0;
            chartFunction_RPB.Text = "chartFunction";
            title1.Name = "Title1";
            title1.Text = "График функции";
            chartFunction_RPB.Titles.Add(title1);
            // 
            // splitter_RPB
            // 
            splitter_RPB.Location = new Point(254, 107);
            splitter_RPB.Name = "splitter_RPB";
            splitter_RPB.Size = new Size(4, 296);
            splitter_RPB.TabIndex = 1;
            splitter_RPB.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 403);
            Controls.Add(splitter_RPB);
            Controls.Add(panelName_RPB);
            Controls.Add(panelTask_RPB);
            Controls.Add(panelVvod_RPB);
            MinimumSize = new Size(800, 450);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 13 | Ромашкина П. Б.";
            panelVvod_RPB.ResumeLayout(false);
            groupBoxVvod_RPB.ResumeLayout(false);
            groupBoxVvod_RPB.PerformLayout();
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            panelTask_RPB.ResumeLayout(false);
            groupBoxRes_RPB.ResumeLayout(false);
            groupBoxRes_RPB.PerformLayout();
            panelName_RPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_RPB).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelVvod_RPB;
        private Panel panelTask_RPB;
        private Panel panelName_RPB;
        private Splitter splitter_RPB;
        private GroupBox groupBoxRes_RPB;
        private Button buttonDone_RPB;
        private Button buttonSave_RPB;
        private Button buttonHelp_RPB;
        private GroupBox groupBoxTask_RPB;
        private TextBox textBoxRes_RPB;
        private GroupBox groupBoxVvod_RPB;
        private TextBox textBoxEnd_RPB;
        private TextBox textBoxStart_RPB;
        private Label labelEnd_RPB;
        private Label labelStart_RPB;
        private TextBox textBoxTask_RPB;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_RPB;
    }
}
