using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.RomashkinaPB.Sprint6.Task0.V17.Lib;

namespace Tyuiu.RomashkinaPB.Sprint6.Task0.V17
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
            textBoxVarA_RPB = new TextBox();
            buttonDone_RPB = new Button();
            buttonHelp_RPB = new Button();
            pictureBoxFormula_RPB = new PictureBox();
            labelX_RPB = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            textBoxResult_RPB = new TextBox();
            labelResult_RPB = new Label();
            GroupBox = new GroupBox();
            textBoxTask = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RPB).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            GroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxVarA_RPB
            // 
            textBoxVarA_RPB.Location = new Point(20, 60);
            textBoxVarA_RPB.Name = "textBoxVarA_RPB";
            textBoxVarA_RPB.Size = new Size(125, 27);
            textBoxVarA_RPB.TabIndex = 0;
            textBoxVarA_RPB.KeyPress += textBoxVarA_RPB_KeyPress;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.FlatStyle = FlatStyle.Flat;
            buttonDone_RPB.Location = new Point(644, 388);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(144, 50);
            buttonDone_RPB.TabIndex = 2;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = true;
            buttonDone_RPB.Click += buttonDone_RPB_Click1;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.FlatStyle = FlatStyle.Flat;
            buttonHelp_RPB.Location = new Point(558, 388);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(70, 50);
            buttonHelp_RPB.TabIndex = 3;
            buttonHelp_RPB.Text = "?";
            buttonHelp_RPB.UseVisualStyleBackColor = true;
            // 
            // pictureBoxFormula_RPB
            // 
            pictureBoxFormula_RPB.Image = Properties.Resources.MORwOZh_LTYg8P0cYMjURTUz1_jShdv6XtIDrLAkqDqCRLQxKeoSl_0pGhJrwPJw4LOXH0tDMmVeUPz7ccwT_fkJ;
            pictureBoxFormula_RPB.Location = new Point(618, 52);
            pictureBoxFormula_RPB.Name = "pictureBoxFormula_RPB";
            pictureBoxFormula_RPB.Size = new Size(94, 66);
            pictureBoxFormula_RPB.TabIndex = 6;
            pictureBoxFormula_RPB.TabStop = false;
            // 
            // labelX_RPB
            // 
            labelX_RPB.AutoSize = true;
            labelX_RPB.Location = new Point(20, 37);
            labelX_RPB.Name = "labelX_RPB";
            labelX_RPB.Size = new Size(114, 20);
            labelX_RPB.TabIndex = 8;
            labelX_RPB.Text = "Переменная X:";
            labelX_RPB.Click += labelX_RPB_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelX_RPB);
            groupBox1.Controls.Add(textBoxVarA_RPB);
            groupBox1.Location = new Point(34, 249);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(357, 125);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод данных";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxResult_RPB);
            groupBox2.Controls.Add(labelResult_RPB);
            groupBox2.Location = new Point(444, 249);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(344, 125);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // textBoxResult_RPB
            // 
            textBoxResult_RPB.Location = new Point(17, 60);
            textBoxResult_RPB.Name = "textBoxResult_RPB";
            textBoxResult_RPB.ReadOnly = true;
            textBoxResult_RPB.Size = new Size(125, 27);
            textBoxResult_RPB.TabIndex = 1;
            // 
            // labelResult_RPB
            // 
            labelResult_RPB.AutoSize = true;
            labelResult_RPB.Location = new Point(17, 37);
            labelResult_RPB.Name = "labelResult_RPB";
            labelResult_RPB.Size = new Size(78, 20);
            labelResult_RPB.TabIndex = 0;
            labelResult_RPB.Text = "Результат:";
            // 
            // GroupBox
            // 
            GroupBox.Controls.Add(textBoxTask);
            GroupBox.Location = new Point(20, 25);
            GroupBox.Name = "GroupBox";
            GroupBox.Size = new Size(753, 218);
            GroupBox.TabIndex = 11;
            GroupBox.TabStop = false;
            GroupBox.Text = "Условие";
            // 
            // textBoxTask
            // 
            textBoxTask.Location = new Point(23, 27);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.Size = new Size(569, 169);
            textBoxTask.TabIndex = 0;
            textBoxTask.Text = "Вычислить выражение по формуле";
            textBoxTask.TextChanged += textBox1_TextChanged;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_RPB);
            Controls.Add(buttonDone_RPB);
            Controls.Add(pictureBoxFormula_RPB);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(GroupBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 17 | Ромашкина П.Б.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RPB).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            GroupBox.ResumeLayout(false);
            GroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxVarA_RPB;
        private Button buttonDone_RPB;
        private Button buttonHelp_RPB;
        private PictureBox pictureBoxFormula_RPB;
        private Label labelX_RPB;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox GroupBox;
        private TextBox textBoxResult_RPB;
        private Label labelResult_RPB;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBoxTask;
    }
}
