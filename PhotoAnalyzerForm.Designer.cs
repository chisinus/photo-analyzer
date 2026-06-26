﻿﻿﻿namespace PhotoAnalyzer
{
    partial class PhotoAnalyzer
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
            tbPath = new TextBox();
            btnBrowse = new Button();
            btnProcess = new Button();
            lbProcessed = new ListBox();
            groupBox1 = new GroupBox();
            rbFile = new RadioButton();
            rbFolder = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tbPath
            // 
            tbPath.Location = new Point(44, 43);
            tbPath.Name = "tbPath";
            tbPath.Size = new Size(369, 23);
            tbPath.TabIndex = 0;
            tbPath.TextChanged += TbPath_TextChanged;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(586, 41);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(75, 23);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnProcess
            // 
            btnProcess.Enabled = false;
            btnProcess.Location = new Point(44, 72);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(369, 39);
            btnProcess.TabIndex = 2;
            btnProcess.Text = "Process";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += btnProcess_Click;
            // 
            // lbProcessed
            // 
            lbProcessed.FormattingEnabled = true;
            lbProcessed.Location = new Point(44, 128);
            lbProcessed.Name = "lbProcessed";
            lbProcessed.Size = new Size(698, 604);
            lbProcessed.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFile);
            groupBox1.Controls.Add(rbFolder);
            groupBox1.Location = new Point(419, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(152, 45);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selection Mode";
            // 
            // rbFile
            // 
            rbFile.AutoSize = true;
            rbFile.Location = new Point(96, 18);
            rbFile.Name = "rbFile";
            rbFile.Size = new Size(43, 19);
            rbFile.TabIndex = 1;
            rbFile.Text = "File";
            rbFile.UseVisualStyleBackColor = true;
            // 
            // rbFolder
            // 
            rbFolder.AutoSize = true;
            rbFolder.Checked = true;
            rbFolder.Location = new Point(16, 18);
            rbFolder.Name = "rbFolder";
            rbFolder.Size = new Size(58, 19);
            rbFolder.TabIndex = 0;
            rbFolder.TabStop = true;
            rbFolder.Text = "Folder";
            rbFolder.UseVisualStyleBackColor = true;
            // 
            // PhotoAnalyzer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 759);
            Controls.Add(groupBox1);
            Controls.Add(lbProcessed);
            Controls.Add(btnProcess);
            Controls.Add(btnBrowse);
            Controls.Add(tbPath);
            Name = "PhotoAnalyzer";
            Text = "Photo Analyzer";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnBrowse;
        private Button btnProcess;
        private ListBox lbProcessed;
        private GroupBox groupBox1;
        private RadioButton rbFile;
        private RadioButton rbFolder;
        private TextBox tbPath;
    }
}
