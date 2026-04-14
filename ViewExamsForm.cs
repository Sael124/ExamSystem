using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamSystem
{
    public partial class ViewExamsForm : Form
    {
        public ViewExamsForm()
        {
            InitializeComponent();
        }

        private void ViewExamsForm_Load(object sender, EventArgs e)
        {
            dgvExams.Columns.Clear();
            dgvExams.Rows.Clear();

            dgvExams.Columns.Add("FileName", "שם הקובץ");
            dgvExams.Columns.Add("QuestionCount", "מספר שאלות");
            dgvExams.Columns.Add("Category", "קטגוריה");

            string folderPath = "Exams";
            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("לא נמצאו מבחנים.");
                return;
            }

            var files = Directory.GetFiles(folderPath, "Exam_*.csv");

            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file);
                string[] lines = File.ReadAllLines(file, Encoding.UTF8);

                int questionCount = lines.Length - 1; // חוץ מהכותרת

                string category = "";
                if (lines.Length > 1)
                {
                    string[] firstLine = lines[1].Split(',');
                    if (firstLine.Length >= 7)
                        category = firstLine[6]; // עמודה 6 = קטגוריה
                }

                dgvExams.Rows.Add(fileName, questionCount, category);
            }

        }

        private void btnDeleteExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.SelectedRows.Count == 0)
            {
                MessageBox.Show("בחר מבחן למחיקה.");
                return;
            }

            string fileName = dgvExams.SelectedRows[0].Cells[0].Value.ToString();
            string fullPath = Path.Combine("Exams", fileName);

            var result = MessageBox.Show($"האם למחוק את המבחן {fileName}?", "אישור מחיקה", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    File.Delete(fullPath);
                    dgvExams.Rows.RemoveAt(dgvExams.SelectedRows[0].Index);
                    MessageBox.Show("המבחן נמחק בהצלחה.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("שגיאה בעת מחיקה: " + ex.Message);
                }
            }
        }

        private void btnViewExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.SelectedRows.Count == 0)
            {
                MessageBox.Show("בחר מבחן לצפייה.");
                return;
            }

            string fileName = dgvExams.SelectedRows[0].Cells[0].Value.ToString();
            string fullPath = Path.Combine("Exams", fileName);

            if (!File.Exists(fullPath))
            {
                MessageBox.Show("הקובץ לא נמצא.");
                return;
            }

            // קריאה והצגה בחלון חדש
            ExamPreviewForm previewForm = new ExamPreviewForm(fullPath);
            previewForm.ShowDialog();
        }
    }
}
