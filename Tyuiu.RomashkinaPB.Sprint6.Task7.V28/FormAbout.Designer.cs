namespace Tyuiu.RomashkinaPB.Sprint6.Task7.V28
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxAbout_RPB = new TextBox();
            buttonOK_RPB = new Button();
            SuspendLayout();
            // 
            // textBoxAbout_RPB
            // 
            textBoxAbout_RPB.Location = new Point(19, 18);
            textBoxAbout_RPB.Multiline = true;
            textBoxAbout_RPB.Name = "textBoxAbout_RPB";
            textBoxAbout_RPB.Size = new Size(322, 196);
            textBoxAbout_RPB.TabIndex = 0;
            textBoxAbout_RPB.Text = "Разработчица: Ромашкина П.Б.\r\nгруппа АСОиУб-26-1\r\n\r\nПрограмма разработана в рамках изучения языка C#\r\n\r\nТюменский индустриальный университет 2026\r\n";
            // 
            // buttonOK_RPB
            // 
            buttonOK_RPB.FlatStyle = FlatStyle.Flat;
            buttonOK_RPB.Location = new Point(455, 212);
            buttonOK_RPB.Name = "buttonOK_RPB";
            buttonOK_RPB.Size = new Size(94, 29);
            buttonOK_RPB.TabIndex = 1;
            buttonOK_RPB.Text = "ОК";
            buttonOK_RPB.UseVisualStyleBackColor = true;
            buttonOK_RPB.Click += this.buttonOK_RPB_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 253);
            Controls.Add(buttonOK_RPB);
            Controls.Add(textBoxAbout_RPB);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAbout_RPB;
        private Button buttonOK_RPB;
    }
}