
namespace ExamSystem
{
    partial class StudentMainForm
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
            this.btnPracticeExam = new System.Windows.Forms.Button();
            this.btnViewHistory = new System.Windows.Forms.Button();
            this.btnProgressTracking = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnPracticeExam
            // 
            this.btnPracticeExam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPracticeExam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnPracticeExam.Location = new System.Drawing.Point(143, 128);
            this.btnPracticeExam.Name = "btnPracticeExam";
            this.btnPracticeExam.Size = new System.Drawing.Size(130, 30);
            this.btnPracticeExam.TabIndex = 0;
            this.btnPracticeExam.Text = "בחירת מבחן";
            this.btnPracticeExam.UseVisualStyleBackColor = true;
            this.btnPracticeExam.Click += new System.EventHandler(this.btnPracticeExam_Click);
            // 
            // btnViewHistory
            // 
            this.btnViewHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnViewHistory.Location = new System.Drawing.Point(143, 179);
            this.btnViewHistory.Name = "btnViewHistory";
            this.btnViewHistory.Size = new System.Drawing.Size(130, 30);
            this.btnViewHistory.TabIndex = 1;
            this.btnViewHistory.Text = "היסטורית ציונים";
            this.btnViewHistory.UseVisualStyleBackColor = true;
            this.btnViewHistory.Click += new System.EventHandler(this.btnViewHistory_Click);
            // 
            // btnProgressTracking
            // 
            this.btnProgressTracking.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProgressTracking.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnProgressTracking.Location = new System.Drawing.Point(143, 232);
            this.btnProgressTracking.Name = "btnProgressTracking";
            this.btnProgressTracking.Size = new System.Drawing.Size(130, 30);
            this.btnProgressTracking.TabIndex = 2;
            this.btnProgressTracking.Text = "התקדמות אישית\r\n\r\n";
            this.btnProgressTracking.UseVisualStyleBackColor = true;
            this.btnProgressTracking.Click += new System.EventHandler(this.btnProgressTracking_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Image = global::ExamSystem.Properties.Resources._22;
            this.label1.Location = new System.Drawing.Point(126, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 32);
            this.label1.TabIndex = 3;
            this.label1.Text = "שלום סטודנט";
            // 
            // StudentMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ExamSystem.Properties.Resources._22;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(418, 332);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnProgressTracking);
            this.Controls.Add(this.btnViewHistory);
            this.Controls.Add(this.btnPracticeExam);
            this.DoubleBuffered = true;
            this.Name = "StudentMainForm";
            this.Text = "StudentMainForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StudentMainForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPracticeExam;
        private System.Windows.Forms.Button btnViewHistory;
        private System.Windows.Forms.Button btnProgressTracking;
        private System.Windows.Forms.Label label1;
    }
}