
namespace ExamSystem
{
    partial class StudentExamForm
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
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.rdoA = new System.Windows.Forms.RadioButton();
            this.rdoB = new System.Windows.Forms.RadioButton();
            this.rdoC = new System.Windows.Forms.RadioButton();
            this.rdoD = new System.Windows.Forms.RadioButton();
            this.btnNext = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblQuestionText.Location = new System.Drawing.Point(22, 9);
            this.lblQuestionText.MaximumSize = new System.Drawing.Size(500, 100);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblQuestionText.Size = new System.Drawing.Size(475, 80);
            this.lblQuestionText.TabIndex = 0;
            this.lblQuestionText.Text = "label1";
            this.lblQuestionText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblQuestionText.Click += new System.EventHandler(this.lblQuestionText_Click);
            // 
            // rdoA
            // 
            this.rdoA.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.rdoA.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.rdoA.Location = new System.Drawing.Point(156, 178);
            this.rdoA.Name = "rdoA";
            this.rdoA.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoA.Size = new System.Drawing.Size(250, 30);
            this.rdoA.TabIndex = 1;
            this.rdoA.TabStop = true;
            this.rdoA.Text = "radioButton1";
            this.rdoA.UseVisualStyleBackColor = true;
            // 
            // rdoB
            // 
            this.rdoB.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.rdoB.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.rdoB.Location = new System.Drawing.Point(156, 251);
            this.rdoB.Name = "rdoB";
            this.rdoB.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoB.Size = new System.Drawing.Size(250, 30);
            this.rdoB.TabIndex = 2;
            this.rdoB.TabStop = true;
            this.rdoB.Text = "radioButton1";
            this.rdoB.UseVisualStyleBackColor = true;
            // 
            // rdoC
            // 
            this.rdoC.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.rdoC.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.rdoC.Location = new System.Drawing.Point(156, 320);
            this.rdoC.Name = "rdoC";
            this.rdoC.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoC.Size = new System.Drawing.Size(250, 30);
            this.rdoC.TabIndex = 3;
            this.rdoC.TabStop = true;
            this.rdoC.Text = "radioButton2";
            this.rdoC.UseVisualStyleBackColor = true;
            // 
            // rdoD
            // 
            this.rdoD.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.rdoD.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.rdoD.Location = new System.Drawing.Point(156, 393);
            this.rdoD.Name = "rdoD";
            this.rdoD.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoD.Size = new System.Drawing.Size(250, 30);
            this.rdoD.TabIndex = 4;
            this.rdoD.TabStop = true;
            this.rdoD.Text = "radioButton3";
            this.rdoD.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnNext.Location = new System.Drawing.Point(203, 510);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(90, 33);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "button1";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // StudentExamForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ExamSystem.Properties.Resources.ששאלות;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(521, 570);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.rdoD);
            this.Controls.Add(this.rdoC);
            this.Controls.Add(this.rdoB);
            this.Controls.Add(this.rdoA);
            this.Controls.Add(this.lblQuestionText);
            this.Name = "StudentExamForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "StudentExamForm";
            this.Load += new System.EventHandler(this.StudentExamForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.RadioButton rdoA;
        private System.Windows.Forms.RadioButton rdoB;
        private System.Windows.Forms.RadioButton rdoC;
        private System.Windows.Forms.RadioButton rdoD;
        private System.Windows.Forms.Button btnNext;
    }
}