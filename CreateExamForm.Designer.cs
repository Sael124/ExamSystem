
namespace ExamSystem
{
    partial class CreateExamForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numQuestionCount = new System.Windows.Forms.NumericUpDown();
            this.btnGenerateExam = new System.Windows.Forms.Button();
            this.btnViewExams = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuestionCount)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(295, 163);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "קטגוריה";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(103, 163);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(121, 24);
            this.cmbCategory.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label2.Location = new System.Drawing.Point(284, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "רמת קושי\n";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Location = new System.Drawing.Point(103, 231);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(121, 24);
            this.cmbDifficulty.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Location = new System.Drawing.Point(255, 298);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "מספר שאלות\n";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // numQuestionCount
            // 
            this.numQuestionCount.Location = new System.Drawing.Point(103, 298);
            this.numQuestionCount.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numQuestionCount.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numQuestionCount.Name = "numQuestionCount";
            this.numQuestionCount.Size = new System.Drawing.Size(120, 22);
            this.numQuestionCount.TabIndex = 5;
            this.numQuestionCount.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnGenerateExam
            // 
            this.btnGenerateExam.BackColor = System.Drawing.SystemColors.HighlightText;
            this.btnGenerateExam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGenerateExam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnGenerateExam.Location = new System.Drawing.Point(179, 367);
            this.btnGenerateExam.Name = "btnGenerateExam";
            this.btnGenerateExam.Size = new System.Drawing.Size(104, 30);
            this.btnGenerateExam.TabIndex = 6;
            this.btnGenerateExam.Text = "צור מבחן\n\n";
            this.btnGenerateExam.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGenerateExam.UseVisualStyleBackColor = false;
            this.btnGenerateExam.Click += new System.EventHandler(this.btnGenerateExam_Click);
            // 
            // btnViewExams
            // 
            this.btnViewExams.BackColor = System.Drawing.SystemColors.HighlightText;
            this.btnViewExams.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewExams.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnViewExams.Location = new System.Drawing.Point(136, 472);
            this.btnViewExams.Name = "btnViewExams";
            this.btnViewExams.Size = new System.Drawing.Size(180, 30);
            this.btnViewExams.TabIndex = 7;
            this.btnViewExams.Text = "היסטורית מבחנים";
            this.btnViewExams.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnViewExams.UseVisualStyleBackColor = false;
            this.btnViewExams.Click += new System.EventHandler(this.btnViewExams_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Image = global::ExamSystem.Properties.Resources.יצירת_שאלות3;
            this.label4.Location = new System.Drawing.Point(154, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 35);
            this.label4.TabIndex = 8;
            this.label4.Text = "יצירת מבחן";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // CreateExamForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.BackgroundImage = global::ExamSystem.Properties.Resources.יצירת_שאלות2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(455, 540);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnViewExams);
            this.Controls.Add(this.btnGenerateExam);
            this.Controls.Add(this.numQuestionCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbDifficulty);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.label1);
            this.Name = "CreateExamForm";
            this.Text = "CreateExamForm";
            this.Load += new System.EventHandler(this.CreateExamForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuestionCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numQuestionCount;
        private System.Windows.Forms.Button btnGenerateExam;
        private System.Windows.Forms.Button btnViewExams;
        private System.Windows.Forms.Label label4;
    }
}