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
    public partial class StudentsStatisticsForm : Form
    {
        string path = "results.csv";

        public StudentsStatisticsForm()
        {
            InitializeComponent();
        }

        private void StudentsStatisticsForm_Load(object sender, EventArgs e)
        {
            if (!File.Exists(path)) return;

            var lines = File.ReadAllLines(path, Encoding.UTF8).Skip(1); // דילוג על שורת כותרת

            Dictionary<string, List<int>> examScores = new Dictionary<string, List<int>>();
            List<(string user, string exam, int score)> allScores = new List<(string, string, int)>();

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                string username = parts[0];
                string exam = parts[1];
                string scoreText = parts[2].Split(' ')[0]; // "4/5"
                var sp = scoreText.Split('/');
                int percent = (int)((double)int.Parse(sp[0]) / int.Parse(sp[1]) * 100);

                // לכל מבחן אוספים את הציונים
                if (!examScores.ContainsKey(exam))
                    examScores[exam] = new List<int>();
                examScores[exam].Add(percent);

                allScores.Add((username, exam, percent));
            }
            // הגדרת הטבלה
            dgvExamAverages.Columns.Clear();
            dgvExamAverages.Rows.Clear();
            dgvExamAverages.Columns.Add("Exam", "שם מבחן");
            dgvExamAverages.Columns.Add("Avg", "ממוצע ציונים");

            foreach (var entry in examScores)
            {
                int avg = (int)entry.Value.Average();
                dgvExamAverages.Rows.Add(entry.Key, avg + "%");
            }
            var top = allScores.OrderByDescending(x => x.score).First();
            var low = allScores.OrderBy(x => x.score).First();
            
            lblHighest.Text = $"{top.score}% - { top.user}";
            lblLowest.Text = $"{low.score}% - { low.user}";
            int highCount = allScores.Count(x => x.score >= 80);
            int midCount = allScores.Count(x => x.score >= 60 && x.score < 80);
            int lowCount = allScores.Count(x => x.score < 60);

            lblHighCount.Text = $"80% ומעלה: {highCount}";
            lblMidCount.Text = $"60%-79%: {midCount}";
            lblLowCount.Text = $"מתחת ל־60%: {lowCount}";
        }

        private void lblMidCount_Click(object sender, EventArgs e)
        {

        }
    }
}

