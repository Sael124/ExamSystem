
namespace ExamSystem
{
    partial class StudentsStatisticsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvExamAverages = new System.Windows.Forms.DataGridView();
            this.lblHighest = new System.Windows.Forms.Label();
            this.lblLowest = new System.Windows.Forms.Label();
            this.lblHighCount = new System.Windows.Forms.Label();
            this.lblMidCount = new System.Windows.Forms.Label();
            this.lblLowCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExamAverages)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvExamAverages
            // 
            this.dgvExamAverages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvExamAverages.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvExamAverages.Location = new System.Drawing.Point(92, 89);
            this.dgvExamAverages.Name = "dgvExamAverages";
            this.dgvExamAverages.RowHeadersWidth = 51;
            this.dgvExamAverages.RowTemplate.Height = 24;
            this.dgvExamAverages.Size = new System.Drawing.Size(330, 240);
            this.dgvExamAverages.TabIndex = 0;
            // 
            // lblHighest
            // 
            this.lblHighest.AutoSize = true;
            this.lblHighest.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHighest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHighest.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblHighest.Location = new System.Drawing.Point(132, 363);
            this.lblHighest.Name = "lblHighest";
            this.lblHighest.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHighest.Size = new System.Drawing.Size(55, 25);
            this.lblHighest.TabIndex = 1;
            this.lblHighest.Text = "label1";
            this.lblHighest.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowest
            // 
            this.lblLowest.AutoSize = true;
            this.lblLowest.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblLowest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLowest.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblLowest.Location = new System.Drawing.Point(132, 397);
            this.lblLowest.Name = "lblLowest";
            this.lblLowest.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLowest.Size = new System.Drawing.Size(57, 25);
            this.lblLowest.TabIndex = 2;
            this.lblLowest.Text = "label2";
            // 
            // lblHighCount
            // 
            this.lblHighCount.AutoSize = true;
            this.lblHighCount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblHighCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHighCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblHighCount.Location = new System.Drawing.Point(376, 458);
            this.lblHighCount.Name = "lblHighCount";
            this.lblHighCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHighCount.Size = new System.Drawing.Size(52, 22);
            this.lblHighCount.TabIndex = 3;
            this.lblHighCount.Text = "label3";
            this.lblHighCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMidCount
            // 
            this.lblMidCount.AutoSize = true;
            this.lblMidCount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblMidCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMidCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblMidCount.Location = new System.Drawing.Point(219, 458);
            this.lblMidCount.Name = "lblMidCount";
            this.lblMidCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblMidCount.Size = new System.Drawing.Size(53, 22);
            this.lblMidCount.TabIndex = 4;
            this.lblMidCount.Text = "label4";
            this.lblMidCount.Click += new System.EventHandler(this.lblMidCount_Click);
            // 
            // lblLowCount
            // 
            this.lblLowCount.AutoSize = true;
            this.lblLowCount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblLowCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLowCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblLowCount.Location = new System.Drawing.Point(60, 458);
            this.lblLowCount.Name = "lblLowCount";
            this.lblLowCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLowCount.Size = new System.Drawing.Size(52, 22);
            this.lblLowCount.TabIndex = 5;
            this.lblLowCount.Text = "label5";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.ForeColor = System.Drawing.Color.ForestGreen;
            this.label1.Location = new System.Drawing.Point(290, 363);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "הציון הגבוה";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(290, 397);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "הציון הנמוך";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Image = global::ExamSystem.Properties.Resources.eeee;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Location = new System.Drawing.Point(171, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 32);
            this.label3.TabIndex = 8;
            this.label3.Text = "ניתוח סטטיסטי";
            // 
            // StudentsStatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.BackgroundImage = global::ExamSystem.Properties.Resources.eeee;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(537, 518);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLowCount);
            this.Controls.Add(this.lblMidCount);
            this.Controls.Add(this.lblHighCount);
            this.Controls.Add(this.lblLowest);
            this.Controls.Add(this.lblHighest);
            this.Controls.Add(this.dgvExamAverages);
            this.DoubleBuffered = true;
            this.Name = "StudentsStatisticsForm";
            this.Text = "StudentsStatisticsForm";
            this.Load += new System.EventHandler(this.StudentsStatisticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExamAverages)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvExamAverages;
        private System.Windows.Forms.Label lblHighest;
        private System.Windows.Forms.Label lblLowest;
        private System.Windows.Forms.Label lblHighCount;
        private System.Windows.Forms.Label lblMidCount;
        private System.Windows.Forms.Label lblLowCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}