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
    public partial class StudentExamForm : Form
    {
        private string examPath;
        private string username;
        private List<string[]> questions = new List<string[]>();
        private int currentQuestionIndex = 0;
        private Dictionary<int, string> selectedAnswers = new Dictionary<int, string>();

        public StudentExamForm(string filePath, string username)
        {
            InitializeComponent();
            this.examPath = filePath;
            this.username = username;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string selected = "";
            if (rdoA.Checked) selected = "A";
            else if (rdoB.Checked) selected = "B";
            else if (rdoC.Checked) selected = "C";
            else if (rdoD.Checked) selected = "D";

            if (selected != "")
                selectedAnswers[currentQuestionIndex] = selected;

            currentQuestionIndex++;
            DisplayQuestion();
        }

        private void StudentExamForm_Load(object sender, EventArgs e)
        {
            var lines = File.ReadAllLines(examPath, Encoding.UTF8).Skip(1); // דילוג על כותרת
            foreach (var line in lines)
            {
                questions.Add(line.Split(','));
            }

            DisplayQuestion();
        }

        private void DisplayQuestion()
        {
            if (currentQuestionIndex >= questions.Count)
            {
                FinishExam();
                return;
            }

            var q = questions[currentQuestionIndex];
            lblQuestionText.Text = $"שאלה {currentQuestionIndex + 1} מתוך {questions.Count}:\n{q[0]}"; // טקסט השאלה

            bool isTrueFalse = string.IsNullOrWhiteSpace(q[3]) && string.IsNullOrWhiteSpace(q[4]);

            if (isTrueFalse)
            {
                rdoA.Text = "A. נכון";
                rdoB.Text = "B. לא נכון";
                rdoC.Visible = false;
                rdoD.Visible = false;
            }
            else
            {
                rdoA.Text = "A. " + q[1];
                rdoB.Text = "B. " + q[2];
                rdoC.Text = "C. " + q[3];
                rdoD.Text = "D. " + q[4];
                rdoC.Visible = true;
                rdoD.Visible = true;
            }

            rdoA.Checked = rdoB.Checked = rdoC.Checked = rdoD.Checked = false;

            if (selectedAnswers.ContainsKey(currentQuestionIndex))
            {
                string ans = selectedAnswers[currentQuestionIndex];
                if (ans == "A") rdoA.Checked = true;
                else if (ans == "B") rdoB.Checked = true;
                else if (ans == "C") rdoC.Checked = true;
                else if (ans == "D") rdoD.Checked = true;
            }

            btnNext.Text = (currentQuestionIndex == questions.Count - 1) ? "סיים מבחן" : "הבא";
        }

        private void FinishExam()
        {
            int correct = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                string correctAnswer = questions[i][5]; // עמודה F
                if (selectedAnswers.TryGetValue(i, out string chosen) && chosen == correctAnswer)
                    correct++;
            }

            int total = questions.Count;
            double score = (double)correct / total * 100;

            MessageBox.Show($"המבחן הסתיים.\nתוצאה: {correct} מתוך {total} ({score:F1}%)");

            SaveResult(correct, total);
            this.Close();
        }

        private void SaveResult(int correct, int total)
        {
            string resultLine = $"{username},{Path.GetFileName(examPath)},{correct}/{total} ({(correct * 100 / total)}%),{DateTime.Now:dd/MM/yyyy HH:mm}";

            string resultsPath = "results.csv";
            bool fileExists = File.Exists(resultsPath);

            using (StreamWriter sw = new StreamWriter(resultsPath, true, Encoding.UTF8))
            {
                if (!fileExists)
                    sw.WriteLine("Username,ExamFile,Score,Date");

                sw.WriteLine(resultLine);
            }
        }

        private void lblQuestionText_Click(object sender, EventArgs e)
        {

        }
    }
}
