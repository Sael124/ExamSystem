using System;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Linq;

namespace ExamSystem
{
    public partial class CreateExamForm : Form
    {
        public CreateExamForm()
        {
            InitializeComponent();
        }

        private void CreateExamForm_Load(object sender, EventArgs e)
        {
            // מילוי רמות קושי
            cmbDifficulty.Items.Add("כל הרמות"); // או "ללא סינון"
            cmbDifficulty.Items.AddRange(new string[] { "קל", "בינוני", "קשה" });
            cmbDifficulty.SelectedIndex = 0;


            // מילוי קטגוריות מתוך הקובץ
            string path = "questions.csv";
            if (!File.Exists(path)) return;

            var lines = File.ReadAllLines(path, Encoding.UTF8).Skip(1); // דילוג על שורת כותרת
            var categories = lines.Select(line => line.Split(',')[6].Trim()).Distinct();

            foreach (var cat in categories)
            {
                if (!string.IsNullOrWhiteSpace(cat))
                    cmbCategory.Items.Add(cat);
            }

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void btnGenerateExam_Click(object sender, EventArgs e)
        {
            string filePath = "questions.csv";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("קובץ שאלות לא קיים.");
                return;
            }

            string selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "";
            string selectedDifficulty = cmbDifficulty.SelectedItem?.ToString() ?? "";
            int questionCount = (int)numQuestionCount.Value;

            var allLines = File.ReadAllLines(filePath, Encoding.UTF8).ToList();
            var header = allLines[0];
            var filtered = allLines
                .Skip(1)
                .Where(line =>
                {
                    var parts = line.Split(',');

                    bool categoryMatch = parts[6].Trim() == selectedCategory;
                    bool difficultyMatch = (selectedDifficulty == "כל הרמות") || parts[7].Trim() == selectedDifficulty;

                    return categoryMatch && difficultyMatch;
                })

                .ToList();

            if (filtered.Count < questionCount)
            {
                MessageBox.Show("לא נמצאו מספיק שאלות מתאימות.");
                return;
            }

            // ערבוב ובחירה אקראית
            var random = new Random();
            var selectedQuestions = filtered.OrderBy(x => random.Next()).Take(questionCount).ToList();

            // יצירת תיקייה אם לא קיימת
            string examDir = "Exams";
            if (!Directory.Exists(examDir))
                Directory.CreateDirectory(examDir);

            // שמירת קובץ מבחן חדש
            string examFileName = $"Exam_{DateTime.Now.Ticks}.csv";
            string fullPath = Path.Combine(examDir, examFileName);

            selectedQuestions.Insert(0, header); // הוספת כותרת
            File.WriteAllLines(fullPath, selectedQuestions, Encoding.UTF8);

            MessageBox.Show($"המבחן נוצר בהצלחה!\n{examFileName}");
        }

        private void btnViewExams_Click(object sender, EventArgs e)
        {
            ViewExamsForm form = new ViewExamsForm();
            form.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
