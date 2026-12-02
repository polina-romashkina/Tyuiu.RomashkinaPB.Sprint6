namespace Tyuiu.RomashkinaPB.Sprint6.Task1.V14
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
            labelRes_RPB = new Label();
            textBoxRes_RPB = new TextBox();
            groupBoxVvod_RPB = new GroupBox();
            labelEnd_RPB = new Label();
            labelStart_RPB = new Label();
            textBoxEnd_RPB = new TextBox();
            textBoxStart_RPB = new TextBox();
            buttonHelp_RPB = new Button();
            buttonDone_RPB = new Button();
            groupBoxTask_RPB.SuspendLayout();
            groupBoxRes_RPB.SuspendLayout();
            groupBoxVvod_RPB.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Location = new Point(12, 12);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(399, 314);
            groupBoxTask_RPB.TabIndex = 0;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Условие";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.BackColor = SystemColors.ButtonFace;
            textBoxTask_RPB.Location = new Point(6, 26);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.Size = new Size(384, 282);
            textBoxTask_RPB.TabIndex = 0;
            textBoxTask_RPB.Text = "Протабулировать функцию на заданном диапазоне. Результат записать в виде таблицы";
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(labelRes_RPB);
            groupBoxRes_RPB.Controls.Add(textBoxRes_RPB);
            groupBoxRes_RPB.Location = new Point(467, 12);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(321, 430);
            groupBoxRes_RPB.TabIndex = 1;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод данных";
            // 
            // labelRes_RPB
            // 
            labelRes_RPB.AutoSize = true;
            labelRes_RPB.Location = new Point(24, 34);
            labelRes_RPB.Name = "labelRes_RPB";
            labelRes_RPB.Size = new Size(75, 20);
            labelRes_RPB.TabIndex = 6;
            labelRes_RPB.Text = "Результат";
            labelRes_RPB.Click += label1_Click;
            // 
            // textBoxRes_RPB
            // 
            textBoxRes_RPB.BackColor = SystemColors.ButtonFace;
            textBoxRes_RPB.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxRes_RPB.Location = new Point(6, 57);
            textBoxRes_RPB.Multiline = true;
            textBoxRes_RPB.Name = "textBoxRes_RPB";
            textBoxRes_RPB.ReadOnly = true;
            textBoxRes_RPB.Size = new Size(309, 367);
            textBoxRes_RPB.TabIndex = 0;
            textBoxRes_RPB.TextChanged += textBox2_TextChanged;
            // 
            // groupBoxVvod_RPB
            // 
            groupBoxVvod_RPB.Controls.Add(labelEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(labelStart_RPB);
            groupBoxVvod_RPB.Controls.Add(textBoxEnd_RPB);
            groupBoxVvod_RPB.Controls.Add(textBoxStart_RPB);
            groupBoxVvod_RPB.Location = new Point(12, 332);
            groupBoxVvod_RPB.Name = "groupBoxVvod_RPB";
            groupBoxVvod_RPB.Size = new Size(278, 97);
            groupBoxVvod_RPB.TabIndex = 2;
            groupBoxVvod_RPB.TabStop = false;
            groupBoxVvod_RPB.Text = "Ввод данных";
            // 
            // labelEnd_RPB
            // 
            labelEnd_RPB.AutoSize = true;
            labelEnd_RPB.Location = new Point(149, 37);
            labelEnd_RPB.Name = "labelEnd_RPB";
            labelEnd_RPB.Size = new Size(94, 20);
            labelEnd_RPB.TabIndex = 2;
            labelEnd_RPB.Text = "Конец шага:";
            // 
            // labelStart_RPB
            // 
            labelStart_RPB.AutoSize = true;
            labelStart_RPB.Location = new Point(6, 37);
            labelStart_RPB.Name = "labelStart_RPB";
            labelStart_RPB.Size = new Size(88, 20);
            labelStart_RPB.TabIndex = 1;
            labelStart_RPB.Text = "Старт шага:";
            // 
            // textBoxEnd_RPB
            // 
            textBoxEnd_RPB.BackColor = SystemColors.ButtonFace;
            textBoxEnd_RPB.Location = new Point(149, 60);
            textBoxEnd_RPB.Name = "textBoxEnd_RPB";
            textBoxEnd_RPB.Size = new Size(125, 27);
            textBoxEnd_RPB.TabIndex = 3;
            textBoxEnd_RPB.Text = "5";
            // 
            // textBoxStart_RPB
            // 
            textBoxStart_RPB.BackColor = SystemColors.ButtonFace;
            textBoxStart_RPB.Location = new Point(6, 60);
            textBoxStart_RPB.Name = "textBoxStart_RPB";
            textBoxStart_RPB.Size = new Size(125, 27);
            textBoxStart_RPB.TabIndex = 0;
            textBoxStart_RPB.Text = "-5";
            textBoxStart_RPB.TextChanged += textBox3_TextChanged;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.BackColor = SystemColors.ActiveCaption;
            buttonHelp_RPB.Location = new Point(296, 388);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(57, 41);
            buttonHelp_RPB.TabIndex = 4;
            buttonHelp_RPB.Text = "Справка";
            buttonHelp_RPB.UseVisualStyleBackColor = false;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.BackColor = Color.PaleGreen;
            buttonDone_RPB.Location = new Point(359, 344);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(102, 85);
            buttonDone_RPB.TabIndex = 5;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = false;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone_RPB);
            Controls.Add(buttonHelp_RPB);
            Controls.Add(groupBoxVvod_RPB);
            Controls.Add(groupBoxRes_RPB);
            Controls.Add(groupBoxTask_RPB);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            groupBoxRes_RPB.ResumeLayout(false);
            groupBoxRes_RPB.PerformLayout();
            groupBoxVvod_RPB.ResumeLayout(false);
            groupBoxVvod_RPB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_RPB;
        private TextBox textBoxTask_RPB;
        private GroupBox groupBoxRes_RPB;
        private TextBox textBoxRes_RPB;
        private GroupBox groupBoxVvod_RPB;
        private Label labelEnd_RPB;
        private Label labelStart_RPB;
        private TextBox textBoxStart_RPB;
        private TextBox textBoxEnd_RPB;
        private Button buttonHelp_RPB;
        private Button buttonDone_RPB;
        private Label labelRes_RPB;
    }
}
