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
    public partial class SelectExamForm : Form
    {
        private string loggedInUsername;

        public SelectExamForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;
        }

        private void SelectExamForm_Load(object sender, EventArgs e)
        {
            dgvExams.Columns.Clear();
            dgvExams.Rows.Clear();

            dgvExams.Columns.Add("FileName", "שם הקובץ");
            dgvExams.Columns.Add("QuestionCount", "מספר שאלות");
            dgvExams.Columns.Add("Category", "קטגוריה");

            string folder = "Exams";
            if (!Directory.Exists(folder))
            {
                MessageBox.Show("לא נמצאה תיקיית מבחנים.");
                return;
            }

            var files = Directory.GetFiles(folder, "Exam_*.csv");

            foreach (var file in files)
            {
                string name = Path.GetFileName(file);
                string[] lines = File.ReadAllLines(file, Encoding.UTF8);
                int count = lines.Length - 1;
                string category = (lines.Length > 1) ? lines[1].Split(',')[6] : "";

                dgvExams.Rows.Add(name, count, category);
            }
        }

        private void btnStartExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.SelectedRows.Count == 0)
            {
                MessageBox.Show("יש לבחור מבחן.");
                return;
            }

            string fileName = dgvExams.SelectedRows[0].Cells[0].Value.ToString();
            string fullPath = Path.Combine("Exams", fileName);

            StudentExamForm examForm = new StudentExamForm(fullPath, loggedInUsername);
            examForm.ShowDialog();
        }
    }
}
