namespace Tyuiu.RomashkinaPB.Sprint6.Task3.V12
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
            buttonHelp_RPB = new Button();
            buttonDone_RPB = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBoxRes_RPB = new GroupBox();
            labelRes_RPB = new Label();
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            dataGridViewMatrix = new DataGridView();
            dataGridViewRes_RPB = new DataGridView();
            groupBoxRes_RPB.SuspendLayout();
            groupBoxTask_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_RPB).BeginInit();
            SuspendLayout();
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.BackColor = SystemColors.ScrollBar;
            buttonHelp_RPB.Location = new Point(570, 395);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(53, 29);
            buttonHelp_RPB.TabIndex = 0;
            buttonHelp_RPB.Text = "?";
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            buttonHelp_RPB.Click += buttonHelp_RPB_Click;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = SystemColors.ScrollBar;
            buttonDone_RPB.Location = new Point(651, 395);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(137, 29);
            buttonDone_RPB.TabIndex = 1;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(dataGridViewRes_RPB);
            groupBoxRes_RPB.Controls.Add(labelRes_RPB);
            groupBoxRes_RPB.Location = new Point(554, 12);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(234, 372);
            groupBoxRes_RPB.TabIndex = 2;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод данных";
            // 
            // labelRes_RPB
            // 
            labelRes_RPB.AutoSize = true;
            labelRes_RPB.Location = new Point(19, 32);
            labelRes_RPB.Name = "labelRes_RPB";
            labelRes_RPB.Size = new Size(75, 20);
            labelRes_RPB.TabIndex = 1;
            labelRes_RPB.Text = "Результат";
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Location = new Point(12, 12);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(536, 412);
            groupBoxTask_RPB.TabIndex = 3;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Ввод данных";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.Location = new Point(6, 26);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.ReadOnly = true;
            textBoxTask_RPB.Size = new Size(233, 380);
            textBoxTask_RPB.TabIndex = 0;
            textBoxTask_RPB.Text = "Дан массив 5 на 5 элементов. \r\n-6 -13  -1  -7  10\r\n14 -18  18   1  11\r\n-2 -17 -15 -10  -8\r\n19  -4  -6 -11   8\r\n-17  17  14  13  19";
            // 
            // dataGridViewMatrix
            // 
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix.ColumnHeadersVisible = false;
            dataGridViewMatrix.Location = new Point(266, 38);
            dataGridViewMatrix.Name = "dataGridViewMatrix";
            dataGridViewMatrix.ReadOnly = true;
            dataGridViewMatrix.RowHeadersVisible = false;
            dataGridViewMatrix.RowHeadersWidth = 51;
            dataGridViewMatrix.Size = new Size(276, 346);
            dataGridViewMatrix.TabIndex = 5;
            // 
            // dataGridViewRes_RPB
            // 
            dataGridViewRes_RPB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRes_RPB.ColumnHeadersVisible = false;
            dataGridViewRes_RPB.Location = new Point(6, 55);
            dataGridViewRes_RPB.Name = "dataGridViewRes_RPB";
            dataGridViewRes_RPB.ReadOnly = true;
            dataGridViewRes_RPB.RowHeadersVisible = false;
            dataGridViewRes_RPB.RowHeadersWidth = 51;
            dataGridViewRes_RPB.Size = new Size(222, 311);
            dataGridViewRes_RPB.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewMatrix);
            Controls.Add(groupBoxTask_RPB);
            Controls.Add(groupBoxRes_RPB);
            Controls.Add(buttonDone_RPB);
            Controls.Add(buttonHelp_RPB);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 12 | Ромашкина П. Б.";
            Load += FormMain_Load;
            groupBoxRes_RPB.ResumeLayout(false);
            groupBoxRes_RPB.PerformLayout();
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_RPB).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonHelp_RPB;
        private Button buttonDone_RPB;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBoxRes_RPB;
        private Label labelRes_RPB;
        private GroupBox groupBoxTask_RPB;
        private DataGridView dataGridViewMatrix;
        private TextBox textBoxTask_RPB;
        private DataGridView dataGridViewRes_RPB;
    }
}
