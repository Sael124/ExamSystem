
namespace ExamSystem
{
    partial class ManageQuestionsForm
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
            this.btnEditQuestion = new System.Windows.Forms.Button();
            this.dataGridQuestions = new System.Windows.Forms.DataGridView();
            this.btnDeleteQuestion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridQuestions)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEditQuestion
            // 
            this.btnEditQuestion.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnEditQuestion.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnEditQuestion.Location = new System.Drawing.Point(417, 307);
            this.btnEditQuestion.Name = "btnEditQuestion";
            this.btnEditQuestion.Size = new System.Drawing.Size(130, 36);
            this.btnEditQuestion.TabIndex = 0;
            this.btnEditQuestion.Text = "ערוך שאלה";
            this.btnEditQuestion.UseVisualStyleBackColor = false;
            this.btnEditQuestion.Click += new System.EventHandler(this.btnEditQuestion_Click);
            // 
            // dataGridQuestions
            // 
            this.dataGridQuestions.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridQuestions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridQuestions.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridQuestions.Location = new System.Drawing.Point(42, 44);
            this.dataGridQuestions.Name = "dataGridQuestions";
            this.dataGridQuestions.RowHeadersWidth = 51;
            this.dataGridQuestions.RowTemplate.Height = 24;
            this.dataGridQuestions.Size = new System.Drawing.Size(681, 246);
            this.dataGridQuestions.TabIndex = 1;
            // 
            // btnDeleteQuestion
            // 
            this.btnDeleteQuestion.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnDeleteQuestion.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnDeleteQuestion.Location = new System.Drawing.Point(214, 307);
            this.btnDeleteQuestion.Name = "btnDeleteQuestion";
            this.btnDeleteQuestion.Size = new System.Drawing.Size(130, 36);
            this.btnDeleteQuestion.TabIndex = 2;
            this.btnDeleteQuestion.Text = "מחק שאלה\n\n";
            this.btnDeleteQuestion.UseVisualStyleBackColor = false;
            this.btnDeleteQuestion.Click += new System.EventHandler(this.btnDeleteQuestion_Click);
            // 
            // ManageQuestionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(757, 393);
            this.Controls.Add(this.btnDeleteQuestion);
            this.Controls.Add(this.dataGridQuestions);
            this.Controls.Add(this.btnEditQuestion);
            this.Name = "ManageQuestionsForm";
            this.Text = "ManageQuestionsForm";
            this.Load += new System.EventHandler(this.ManageQuestionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridQuestions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEditQuestion;
        private System.Windows.Forms.DataGridView dataGridQuestions;
        private System.Windows.Forms.Button btnDeleteQuestion;
    }
}