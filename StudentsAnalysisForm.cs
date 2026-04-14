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
    public partial class StudentsAnalysisForm : Form
    {
        public StudentsAnalysisForm()
        {
            InitializeComponent();
        }

        private void StudentsAnalysisForm_Load(object sender, EventArgs e)
        {
            string path = "results.csv";
            if (!File.Exists(path)) return;

            dgvResults.Columns.Clear();
            dgvResults.Rows.Clear();

            dgvResults.Columns.Add("Username", "שם משתמש");
            dgvResults.Columns.Add("Exam", "מבחן");
            dgvResults.Columns.Add("Score", "ציון");
            dgvResults.Columns.Add("Date", "תאריך");

            List<int> allScores = new List<int>();

            var lines = File.ReadAllLines(path, Encoding.UTF8).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');

                string scorePart = parts[2].Split(' ')[0]; // 4/5
                var sp = scorePart.Split('/');
                int percent = (int)((double)int.Parse(sp[0]) / int.Parse(sp[1]) * 100);
                allScores.Add(percent);

                dgvResults.Rows.Add(parts[0], parts[1], percent + "%", parts[3]);
            }

            int avg = (int)allScores.Average();
            lblAvg.Text = $"ממוצע ציונים כולל: {avg}%";

            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("הצג הכל");
            cmbFilter.Items.Add("מתחת ל-60%");
            cmbFilter.Items.Add("60%-79%");
            cmbFilter.Items.Add("80% ומעלה");
            cmbFilter.SelectedIndex = 0;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                if (!row.IsNewRow)
                {
                    string scoreText = row.Cells["Score"].Value.ToString().Replace("%", "");
                    int score = int.Parse(scoreText);

                    switch (cmbFilter.SelectedItem.ToString())
                    {
                        case "הצג הכל":
                            row.Visible = true;
                            break;
                        case "מתחת ל-60%":
                            row.Visible = score < 60;
                            break;
                        case "60%-79%":
                            row.Visible = score >= 60 && score <= 79;
                            break;
                        case "80% ומעלה":
                            row.Visible = score >= 80;
                            break;
                    }
                }
            }
        }
    }
}
