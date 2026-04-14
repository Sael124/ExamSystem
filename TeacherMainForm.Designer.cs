
namespace ExamSystem
{
    partial class TeacherMainForm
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
            this.btnAddQuestion = new System.Windows.Forms.Button();
            this.btnGenerateExam = new System.Windows.Forms.Button();
            this.btnViewStudents = new System.Windows.Forms.Button();
            this.btnViewStatistics = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAddQuestion
            // 
            this.btnAddQuestion.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnAddQuestion.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)), true);
            this.btnAddQuestion.Location = new System.Drawing.Point(166, 136);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(165, 32);
            this.btnAddQuestion.TabIndex = 0;
            this.btnAddQuestion.Text = "יצירת שאלות חדשות";
            this.btnAddQuestion.UseVisualStyleBackColor = true;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);
            // 
            // btnGenerateExam
            // 
            this.btnGenerateExam.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnGenerateExam.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)), true);
            this.btnGenerateExam.Location = new System.Drawing.Point(166, 181);
            this.btnGenerateExam.Name = "btnGenerateExam";
            this.btnGenerateExam.Size = new System.Drawing.Size(165, 32);
            this.btnGenerateExam.TabIndex = 1;
            this.btnGenerateExam.Text = "יצירת מבחן אוטומטי";
            this.btnGenerateExam.UseVisualStyleBackColor = true;
            this.btnGenerateExam.Click += new System.EventHandler(this.btnGenerateExam_Click);
            // 
            // btnViewStudents
            // 
            this.btnViewStudents.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnViewStudents.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)), true);
            this.btnViewStudents.Location = new System.Drawing.Point(167, 231);
            this.btnViewStudents.Name = "btnViewStudents";
            this.btnViewStudents.Size = new System.Drawing.Size(165, 32);
            this.btnViewStudents.TabIndex = 2;
            this.btnViewStudents.Text = "צפייה בנתוני סטודנטים";
            this.btnViewStudents.UseVisualStyleBackColor = true;
            this.btnViewStudents.Click += new System.EventHandler(this.btnViewStudents_Click);
            // 
            // btnViewStatistics
            // 
            this.btnViewStatistics.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnViewStatistics.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)), true);
            this.btnViewStatistics.Location = new System.Drawing.Point(166, 279);
            this.btnViewStatistics.Name = "btnViewStatistics";
            this.btnViewStatistics.Size = new System.Drawing.Size(165, 32);
            this.btnViewStatistics.TabIndex = 3;
            this.btnViewStatistics.Text = "ניתוח סטטיסטי\r\n";
            this.btnViewStatistics.UseVisualStyleBackColor = true;
            this.btnViewStatistics.Click += new System.EventHandler(this.btnViewStatistics_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Image = global::ExamSystem.Properties.Resources._22;
            this.label1.Location = new System.Drawing.Point(160, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 41);
            this.label1.TabIndex = 4;
            this.label1.Text = "שלום מרצה";
            // 
            // TeacherMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ExamSystem.Properties.Resources._22;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(496, 378);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnViewStatistics);
            this.Controls.Add(this.btnViewStudents);
            this.Controls.Add(this.btnGenerateExam);
            this.Controls.Add(this.btnAddQuestion);
            this.DoubleBuffered = true;
            this.Name = "TeacherMainForm";
            this.Text = "TeacherMainForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TeacherMainForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddQuestion;
        private System.Windows.Forms.Button btnGenerateExam;
        private System.Windows.Forms.Button btnViewStudents;
        private System.Windows.Forms.Button btnViewStatistics;
        private System.Windows.Forms.Label label1;
    }
}