
namespace ExamSystem
{
    partial class ViewExamsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvExams = new System.Windows.Forms.DataGridView();
            this.btnDeleteExam = new System.Windows.Forms.Button();
            this.btnViewExam = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvExams
            // 
            this.dgvExams.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvExams.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvExams.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvExams.Location = new System.Drawing.Point(47, 31);
            this.dgvExams.Name = "dgvExams";
            this.dgvExams.RowHeadersWidth = 51;
            this.dgvExams.RowTemplate.Height = 24;
            this.dgvExams.Size = new System.Drawing.Size(530, 290);
            this.dgvExams.TabIndex = 0;
            // 
            // btnDeleteExam
            // 
            this.btnDeleteExam.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDeleteExam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeleteExam.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnDeleteExam.Location = new System.Drawing.Point(350, 336);
            this.btnDeleteExam.Name = "btnDeleteExam";
            this.btnDeleteExam.Size = new System.Drawing.Size(125, 35);
            this.btnDeleteExam.TabIndex = 1;
            this.btnDeleteExam.Text = "מחק מבחן\n\n";
            this.btnDeleteExam.UseVisualStyleBackColor = false;
            this.btnDeleteExam.Click += new System.EventHandler(this.btnDeleteExam_Click);
            // 
            // btnViewExam
            // 
            this.btnViewExam.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnViewExam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnViewExam.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnViewExam.Location = new System.Drawing.Point(117, 338);
            this.btnViewExam.Name = "btnViewExam";
            this.btnViewExam.Size = new System.Drawing.Size(125, 35);
            this.btnViewExam.TabIndex = 2;
            this.btnViewExam.Text = "צפייה בתוכן מבחן\n\n";
            this.btnViewExam.UseVisualStyleBackColor = false;
            this.btnViewExam.Click += new System.EventHandler(this.btnViewExam_Click);
            // 
            // ViewExamsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(610, 398);
            this.Controls.Add(this.btnViewExam);
            this.Controls.Add(this.btnDeleteExam);
            this.Controls.Add(this.dgvExams);
            this.Name = "ViewExamsForm";
            this.Text = "ViewExamsForm";
            this.Load += new System.EventHandler(this.ViewExamsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvExams;
        private System.Windows.Forms.Button btnDeleteExam;
        private System.Windows.Forms.Button btnViewExam;
    }
}