namespace Tyuiu.RomashkinaPB.Sprint6.Task5.V20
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panelTask_RPB = new Panel();
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            buttonDone_RPB = new Button();
            buttonHelp_RPB = new Button();
            buttonOpen_RPB = new Button();
            panelRes_RPB = new Panel();
            chartForm_RPB = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxRes_RPB = new GroupBox();
            dataGridViewRes_RPB = new DataGridView();
            panelTask_RPB.SuspendLayout();
            groupBoxTask_RPB.SuspendLayout();
            panelRes_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartForm_RPB).BeginInit();
            groupBoxRes_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_RPB).BeginInit();
            SuspendLayout();
            // 
            // panelTask_RPB
            // 
            panelTask_RPB.Controls.Add(groupBoxTask_RPB);
            panelTask_RPB.Dock = DockStyle.Top;
            panelTask_RPB.Location = new Point(0, 0);
            panelTask_RPB.Name = "panelTask_RPB";
            panelTask_RPB.Size = new Size(782, 77);
            panelTask_RPB.TabIndex = 0;
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Controls.Add(buttonDone_RPB);
            groupBoxTask_RPB.Controls.Add(buttonHelp_RPB);
            groupBoxTask_RPB.Controls.Add(buttonOpen_RPB);
            groupBoxTask_RPB.Dock = DockStyle.Fill;
            groupBoxTask_RPB.Location = new Point(0, 0);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(782, 77);
            groupBoxTask_RPB.TabIndex = 0;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Условие";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.Location = new Point(19, 20);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.Size = new Size(471, 50);
            textBoxTask_RPB.TabIndex = 3;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = Color.Green;
            buttonDone_RPB.Cursor = Cursors.Hand;
            buttonDone_RPB.Location = new Point(516, 20);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(76, 50);
            buttonDone_RPB.TabIndex = 2;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.BackColor = Color.Yellow;
            buttonHelp_RPB.Cursor = Cursors.Help;
            buttonHelp_RPB.Location = new Point(716, 20);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(72, 50);
            buttonHelp_RPB.TabIndex = 1;
            buttonHelp_RPB.Text = "Справка";
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            buttonHelp_RPB.Click += button2_Click;
            // 
            // buttonOpen_RPB
            // 
            buttonOpen_RPB.BackColor = SystemColors.ActiveCaption;
            buttonOpen_RPB.Cursor = Cursors.Hand;
            buttonOpen_RPB.Location = new Point(608, 20);
            buttonOpen_RPB.Name = "buttonOpen_RPB";
            buttonOpen_RPB.Size = new Size(90, 50);
            buttonOpen_RPB.TabIndex = 0;
            buttonOpen_RPB.Text = "Открыть файл";
            buttonOpen_RPB.UseVisualStyleBackColor = false;
            buttonOpen_RPB.Click += buttonOpen_RPB_Click;
            // 
            // panelRes_RPB
            // 
            panelRes_RPB.Controls.Add(chartForm_RPB);
            panelRes_RPB.Controls.Add(groupBoxRes_RPB);
            panelRes_RPB.Dock = DockStyle.Fill;
            panelRes_RPB.Location = new Point(0, 77);
            panelRes_RPB.Name = "panelRes_RPB";
            panelRes_RPB.Size = new Size(782, 326);
            panelRes_RPB.TabIndex = 0;
            // 
            // chartForm_RPB
            // 
            chartArea1.Name = "ChartArea1";
            chartForm_RPB.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartForm_RPB.Legends.Add(legend1);
            chartForm_RPB.Location = new Point(325, 12);
            chartForm_RPB.Name = "chartForm_RPB";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartForm_RPB.Series.Add(series1);
            chartForm_RPB.Size = new Size(469, 355);
            chartForm_RPB.TabIndex = 1;
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(dataGridViewRes_RPB);
            groupBoxRes_RPB.Location = new Point(9, 12);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(310, 358);
            groupBoxRes_RPB.TabIndex = 0;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод данных";
            // 
            // dataGridViewRes_RPB
            // 
            dataGridViewRes_RPB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRes_RPB.ColumnHeadersVisible = false;
            dataGridViewRes_RPB.Dock = DockStyle.Fill;
            dataGridViewRes_RPB.Location = new Point(3, 23);
            dataGridViewRes_RPB.Name = "dataGridViewRes_RPB";
            dataGridViewRes_RPB.RowHeadersVisible = false;
            dataGridViewRes_RPB.RowHeadersWidth = 51;
            dataGridViewRes_RPB.Size = new Size(304, 332);
            dataGridViewRes_RPB.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 403);
            Controls.Add(panelRes_RPB);
            Controls.Add(panelTask_RPB);
            MinimizeBox = false;
            MinimumSize = new Size(800, 450);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 20 | Ромашкина П. Б.";
            panelTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            panelRes_RPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartForm_RPB).EndInit();
            groupBoxRes_RPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_RPB).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTask_RPB;
        private Panel panelRes_RPB;
        private GroupBox groupBoxTask_RPB;
        private GroupBox groupBoxRes_RPB;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartForm_RPB;
        private DataGridView dataGridViewRes_RPB;
        private TextBox textBoxTask_RPB;
        private Button buttonDone_RPB;
        private Button buttonHelp_RPB;
        private Button buttonOpen_RPB;
    }
}
