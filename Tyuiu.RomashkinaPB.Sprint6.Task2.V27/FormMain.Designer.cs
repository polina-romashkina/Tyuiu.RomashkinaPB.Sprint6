namespace Tyuiu.RomashkinaPB.Sprint6.Task2.V27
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
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            groupBoxRes_RPB = new GroupBox();
            dataGridView1 = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            f = new DataGridViewTextBoxColumn();
            labelRes_RPB = new Label();
            groupBoxVvod_RPB = new GroupBox();
            textBoxEnd_RPB = new TextBox();
            textBoxStart_RPB = new TextBox();
            labelEnd_RPB = new Label();
            labelStart_RPB = new Label();
            buttonHelp_RPB = new Button();
            buttonDone_RPB = new Button();
            groupBoxTask_RPB.SuspendLayout();
            groupBoxRes_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBoxVvod_RPB.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Location = new Point(12, 12);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(467, 198);
            groupBoxTask_RPB.TabIndex = 0;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Условие";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.BackColor = SystemColors.ButtonFace;
            textBoxTask_RPB.Location = new Point(10, 26);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.Size = new Size(435, 166);
            textBoxTask_RPB.TabIndex = 0;
            textBoxTask_RPB.Text = "Протабулировать функцию на заданном диапазоне. Результат вывести в DataGridView и построить график функции.";
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(dataGridView1);
            groupBoxRes_RPB.Controls.Add(labelRes_RPB);
            groupBoxRes_RPB.Location = new Point(485, 12);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(539, 282);
            groupBoxRes_RPB.TabIndex = 1;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод данных";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { X, f });
            dataGridView1.Location = new Point(16, 46);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(219, 230);
            dataGridView1.TabIndex = 1;
            // 
            // X
            // 
            X.HeaderText = "X";
            X.MinimumWidth = 6;
            X.Name = "X";
            X.Width = 50;
            // 
            // f
            // 
            f.HeaderText = "F(X)";
            f.MinimumWidth = 6;
            f.Name = "f";
            f.Width = 125;
            // 
            // labelRes_RPB
            // 
            labelRes_RPB.AutoSize = true;
            labelRes_RPB.Location = new Point(6, 23);
            labelRes_RPB.Name = "labelRes_RPB";
            labelRes_RPB.Size = new Size(75, 20);
            labelRes_RPB.TabIndex = 0;
            labelRes_RPB.Text = "Результат";
            // 
            // groupBoxVvod_RPB
            // 
            groupBoxVvod_RPB.Controls.Add(textBoxEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(textBoxStart_RPB);
            groupBoxVvod_RPB.Controls.Add(labelEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(labelStart_RPB);
            groupBoxVvod_RPB.Location = new Point(12, 216);
            groupBoxVvod_RPB.Name = "groupBoxVvod_RPB";
            groupBoxVvod_RPB.Size = new Size(290, 78);
            groupBoxVvod_RPB.TabIndex = 2;
            groupBoxVvod_RPB.TabStop = false;
            groupBoxVvod_RPB.Text = "Ввод данных";
            // 
            // textBoxEnd_RPB
            // 
            textBoxEnd_RPB.BackColor = SystemColors.ButtonFace;
            textBoxEnd_RPB.Location = new Point(145, 46);
            textBoxEnd_RPB.Name = "textBoxEnd_RPB";
            textBoxEnd_RPB.Size = new Size(107, 27);
            textBoxEnd_RPB.TabIndex = 3;
            textBoxEnd_RPB.Text = "5";
            // 
            // textBoxStart_RPB
            // 
            textBoxStart_RPB.BackColor = SystemColors.Control;
            textBoxStart_RPB.Location = new Point(6, 46);
            textBoxStart_RPB.Name = "textBoxStart_RPB";
            textBoxStart_RPB.Size = new Size(92, 27);
            textBoxStart_RPB.TabIndex = 2;
            textBoxStart_RPB.Text = "-5";
            // 
            // labelEnd_RPB
            // 
            labelEnd_RPB.AutoSize = true;
            labelEnd_RPB.Location = new Point(145, 23);
            labelEnd_RPB.Name = "labelEnd_RPB";
            labelEnd_RPB.Size = new Size(94, 20);
            labelEnd_RPB.TabIndex = 1;
            labelEnd_RPB.Text = "Конец шага:";
            // 
            // labelStart_RPB
            // 
            labelStart_RPB.AutoSize = true;
            labelStart_RPB.Location = new Point(10, 23);
            labelStart_RPB.Name = "labelStart_RPB";
            labelStart_RPB.Size = new Size(88, 20);
            labelStart_RPB.TabIndex = 0;
            labelStart_RPB.Text = "Старт шага:";
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.BackColor = SystemColors.ActiveCaption;
            buttonHelp_RPB.Location = new Point(308, 226);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(50, 68);
            buttonHelp_RPB.TabIndex = 3;
            buttonHelp_RPB.Text = "Справка";
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = Color.LawnGreen;
            buttonDone_RPB.Location = new Point(364, 226);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(115, 68);
            buttonDone_RPB.TabIndex = 4;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            buttonDone_RPB.MouseEnter += buttonDone_RPB_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 306);
            Controls.Add(buttonDone_RPB);
            Controls.Add(buttonHelp_RPB);
            Controls.Add(groupBoxVvod_RPB);
            Controls.Add(groupBoxRes_RPB);
            Controls.Add(groupBoxTask_RPB);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 27 | Ромашкина П. Б. ";
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            groupBoxRes_RPB.ResumeLayout(false);
            groupBoxRes_RPB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBoxVvod_RPB.ResumeLayout(false);
            groupBoxVvod_RPB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_RPB;
        private GroupBox groupBoxRes_RPB;
        private Label labelRes_RPB;
        private GroupBox groupBoxVvod_RPB;
        private Label labelEnd_RPB;
        private Label labelStart_RPB;
        private Button buttonHelp_RPB;
        private Button buttonDone_RPB;
        private TextBox textBoxTask_RPB;
        private TextBox textBoxEnd_RPB;
        private TextBox textBoxStart_RPB;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn f;
    }
}
