namespace Tyuiu.RomashkinaPB.Sprint6.Task7.V28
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
            panelTop_RPB = new Panel();
            buttonSave_RPB = new Button();
            buttonHelp_RPB = new Button();
            buttonDone_RPB = new Button();
            buttonOpenFile_RPB = new Button();
            panelCenter_RPB = new Panel();
            groupBoxTask_RPB = new GroupBox();
            textBoxTask_RPB = new TextBox();
            panelLeft_RPB = new Panel();
            groupBoxVvod_RPB = new GroupBox();
            dataGridViewIn_RPB = new DataGridView();
            splitter_RPB = new Splitter();
            panelRight_RPB = new Panel();
            groupBoxRes_RPB = new GroupBox();
            dataGridViewOut_RPB = new DataGridView();
            openFileDialogTask_RPB = new OpenFileDialog();
            toolTipButton = new ToolTip(components);
            saveFileDialogMatrix = new SaveFileDialog();
            panelTop_RPB.SuspendLayout();
            panelCenter_RPB.SuspendLayout();
            groupBoxTask_RPB.SuspendLayout();
            panelLeft_RPB.SuspendLayout();
            groupBoxVvod_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RPB).BeginInit();
            panelRight_RPB.SuspendLayout();
            groupBoxRes_RPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RPB).BeginInit();
            SuspendLayout();
            // 
            // panelTop_RPB
            // 
            panelTop_RPB.Controls.Add(buttonSave_RPB);
            panelTop_RPB.Controls.Add(buttonHelp_RPB);
            panelTop_RPB.Controls.Add(buttonDone_RPB);
            panelTop_RPB.Controls.Add(buttonOpenFile_RPB);
            panelTop_RPB.Dock = DockStyle.Top;
            panelTop_RPB.Location = new Point(0, 0);
            panelTop_RPB.Name = "panelTop_RPB";
            panelTop_RPB.Size = new Size(800, 78);
            panelTop_RPB.TabIndex = 0;
            // 
            // buttonSave_RPB
            // 
            buttonSave_RPB.Cursor = Cursors.Hand;
            buttonSave_RPB.FlatStyle = FlatStyle.Flat;
            buttonSave_RPB.Location = new Point(206, 3);
            buttonSave_RPB.Name = "buttonSave_RPB";
            buttonSave_RPB.Size = new Size(87, 69);
            buttonSave_RPB.TabIndex = 3;
            buttonSave_RPB.Text = "Сохранить";
            buttonSave_RPB.UseVisualStyleBackColor = true;
            buttonSave_RPB.Click += buttonSave_RPB_Click;
            // 
            // buttonHelp_RPB
            // 
            buttonHelp_RPB.Cursor = Cursors.Help;
            buttonHelp_RPB.FlatStyle = FlatStyle.Flat;
            buttonHelp_RPB.Location = new Point(706, 3);
            buttonHelp_RPB.Name = "buttonHelp_RPB";
            buttonHelp_RPB.Size = new Size(88, 69);
            buttonHelp_RPB.TabIndex = 2;
            buttonHelp_RPB.Text = "Справка";
            buttonHelp_RPB.UseVisualStyleBackColor = true;
            buttonHelp_RPB.Click += buttonHelp_RPB_Click;
            // 
            // buttonDone_RPB
            // 
            buttonDone_RPB.Cursor = Cursors.Hand;
            buttonDone_RPB.FlatStyle = FlatStyle.Flat;
            buttonDone_RPB.Location = new Point(106, 3);
            buttonDone_RPB.Name = "buttonDone_RPB";
            buttonDone_RPB.Size = new Size(94, 69);
            buttonDone_RPB.TabIndex = 1;
            buttonDone_RPB.Text = "Выполнить";
            buttonDone_RPB.UseVisualStyleBackColor = true;
            buttonDone_RPB.Click += buttonDone_RPB_Click;
            // 
            // buttonOpenFile_RPB
            // 
            buttonOpenFile_RPB.Cursor = Cursors.Hand;
            buttonOpenFile_RPB.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_RPB.Location = new Point(3, 3);
            buttonOpenFile_RPB.Name = "buttonOpenFile_RPB";
            buttonOpenFile_RPB.Size = new Size(97, 69);
            buttonOpenFile_RPB.TabIndex = 0;
            buttonOpenFile_RPB.Text = "Открыть файл";
            buttonOpenFile_RPB.UseVisualStyleBackColor = true;
            buttonOpenFile_RPB.Click += buttonOpenFile_RPB_Click;
            // 
            // panelCenter_RPB
            // 
            panelCenter_RPB.Controls.Add(groupBoxTask_RPB);
            panelCenter_RPB.Dock = DockStyle.Top;
            panelCenter_RPB.Location = new Point(0, 78);
            panelCenter_RPB.Name = "panelCenter_RPB";
            panelCenter_RPB.Size = new Size(800, 71);
            panelCenter_RPB.TabIndex = 1;
            // 
            // groupBoxTask_RPB
            // 
            groupBoxTask_RPB.Controls.Add(textBoxTask_RPB);
            groupBoxTask_RPB.Dock = DockStyle.Fill;
            groupBoxTask_RPB.Location = new Point(0, 0);
            groupBoxTask_RPB.Name = "groupBoxTask_RPB";
            groupBoxTask_RPB.Size = new Size(800, 71);
            groupBoxTask_RPB.TabIndex = 0;
            groupBoxTask_RPB.TabStop = false;
            groupBoxTask_RPB.Text = "Условие";
            // 
            // textBoxTask_RPB
            // 
            textBoxTask_RPB.Dock = DockStyle.Fill;
            textBoxTask_RPB.Location = new Point(3, 23);
            textBoxTask_RPB.Multiline = true;
            textBoxTask_RPB.Name = "textBoxTask_RPB";
            textBoxTask_RPB.Size = new Size(794, 45);
            textBoxTask_RPB.TabIndex = 0;
            // 
            // panelLeft_RPB
            // 
            panelLeft_RPB.Controls.Add(groupBoxVvod_RPB);
            panelLeft_RPB.Controls.Add(splitter_RPB);
            panelLeft_RPB.Dock = DockStyle.Left;
            panelLeft_RPB.Location = new Point(0, 149);
            panelLeft_RPB.Name = "panelLeft_RPB";
            panelLeft_RPB.Size = new Size(402, 301);
            panelLeft_RPB.TabIndex = 2;
            // 
            // groupBoxVvod_RPB
            // 
            groupBoxVvod_RPB.Controls.Add(dataGridViewIn_RPB);
            groupBoxVvod_RPB.Dock = DockStyle.Fill;
            groupBoxVvod_RPB.Location = new Point(0, 0);
            groupBoxVvod_RPB.Name = "groupBoxVvod_RPB";
            groupBoxVvod_RPB.Size = new Size(398, 301);
            groupBoxVvod_RPB.TabIndex = 1;
            groupBoxVvod_RPB.TabStop = false;
            groupBoxVvod_RPB.Text = "Ввод данных";
            // 
            // dataGridViewIn_RPB
            // 
            dataGridViewIn_RPB.CausesValidation = false;
            dataGridViewIn_RPB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_RPB.ColumnHeadersVisible = false;
            dataGridViewIn_RPB.Dock = DockStyle.Fill;
            dataGridViewIn_RPB.Location = new Point(3, 23);
            dataGridViewIn_RPB.Name = "dataGridViewIn_RPB";
            dataGridViewIn_RPB.RowHeadersVisible = false;
            dataGridViewIn_RPB.RowHeadersWidth = 51;
            dataGridViewIn_RPB.Size = new Size(392, 275);
            dataGridViewIn_RPB.TabIndex = 0;
            // 
            // splitter_RPB
            // 
            splitter_RPB.Dock = DockStyle.Right;
            splitter_RPB.Location = new Point(398, 0);
            splitter_RPB.Name = "splitter_RPB";
            splitter_RPB.Size = new Size(4, 301);
            splitter_RPB.TabIndex = 0;
            splitter_RPB.TabStop = false;
            // 
            // panelRight_RPB
            // 
            panelRight_RPB.Controls.Add(groupBoxRes_RPB);
            panelRight_RPB.Dock = DockStyle.Fill;
            panelRight_RPB.Location = new Point(402, 149);
            panelRight_RPB.Name = "panelRight_RPB";
            panelRight_RPB.Size = new Size(398, 301);
            panelRight_RPB.TabIndex = 3;
            // 
            // groupBoxRes_RPB
            // 
            groupBoxRes_RPB.Controls.Add(dataGridViewOut_RPB);
            groupBoxRes_RPB.Dock = DockStyle.Fill;
            groupBoxRes_RPB.Location = new Point(0, 0);
            groupBoxRes_RPB.Name = "groupBoxRes_RPB";
            groupBoxRes_RPB.Size = new Size(398, 301);
            groupBoxRes_RPB.TabIndex = 0;
            groupBoxRes_RPB.TabStop = false;
            groupBoxRes_RPB.Text = "Вывод данных";
            // 
            // dataGridViewOut_RPB
            // 
            dataGridViewOut_RPB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_RPB.ColumnHeadersVisible = false;
            dataGridViewOut_RPB.Dock = DockStyle.Fill;
            dataGridViewOut_RPB.Location = new Point(3, 23);
            dataGridViewOut_RPB.Name = "dataGridViewOut_RPB";
            dataGridViewOut_RPB.RowHeadersVisible = false;
            dataGridViewOut_RPB.RowHeadersWidth = 51;
            dataGridViewOut_RPB.Size = new Size(392, 275);
            dataGridViewOut_RPB.TabIndex = 0;
            // 
            // openFileDialogTask_RPB
            // 
            openFileDialogTask_RPB.FileName = "openFileDialog1";
            // 
            // toolTipButton
            // 
            toolTipButton.IsBalloon = true;
            toolTipButton.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelRight_RPB);
            Controls.Add(panelLeft_RPB);
            Controls.Add(panelCenter_RPB);
            Controls.Add(panelTop_RPB);
            MinimumSize = new Size(818, 497);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 28 | Ромашкина П. Б.";
            panelTop_RPB.ResumeLayout(false);
            panelCenter_RPB.ResumeLayout(false);
            groupBoxTask_RPB.ResumeLayout(false);
            groupBoxTask_RPB.PerformLayout();
            panelLeft_RPB.ResumeLayout(false);
            groupBoxVvod_RPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RPB).EndInit();
            panelRight_RPB.ResumeLayout(false);
            groupBoxRes_RPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RPB).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_RPB;
        private Panel panelCenter_RPB;
        private Panel panelLeft_RPB;
        private Panel panelRight_RPB;
        private Button buttonSave_RPB;
        private Button buttonHelp_RPB;
        private Button buttonDone_RPB;
        private Button buttonOpenFile_RPB;
        private Splitter splitter_RPB;
        private GroupBox groupBoxTask_RPB;
        private GroupBox groupBoxVvod_RPB;
        private GroupBox groupBoxRes_RPB;
        private TextBox textBoxTask_RPB;
        private DataGridView dataGridViewIn_RPB;
        private DataGridView dataGridViewOut_RPB;
        private OpenFileDialog openFileDialogTask_RPB;
        private ToolTip toolTipButton;
        private SaveFileDialog saveFileDialogMatrix;
    }
}
