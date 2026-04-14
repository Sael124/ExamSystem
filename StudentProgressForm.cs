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
using System.Windows.Forms.DataVisualization.Charting;

namespace ExamSystem
{
    public partial class StudentProgressForm : Form
    {
        private string username;
        public StudentProgressForm(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void StudentProgressForm_Load(object sender, EventArgs e)
        {
            // הגנה בזמן עיצוב – מונע קריסת ה-Designer
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            string path = "results.csv";
            if (!File.Exists(path))
            {
                lblAverage.Text = "לא נמצאו תוצאות.";
                return;
            }

            var lines = File.ReadAllLines(path, Encoding.UTF8).Skip(1);
            var userLines = lines.Where(line => line.StartsWith(username + ",")).ToList();

            if (userLines.Count == 0)
            {
                lblAverage.Text = "לא נמצאו ציונים.";
                return;
            }

            List<(DateTime date, int score)> data = new List<(DateTime, int)>();

            foreach (var line in userLines)
            {
                var parts = line.Split(',');

                string scoreText = parts[2].Split(' ')[0]; // "4/5"
                var scoreParts = scoreText.Split('/');
                int correct = int.Parse(scoreParts[0]);
                int total = int.Parse(scoreParts[1]);
                int percent = (int)((double)correct / total * 100);

                DateTime date = DateTime.Parse(parts[3]);
                data.Add((date, percent));
            }

            data = data.OrderBy(d => d.date).ToList();

            int avg = (int)data.Select(d => d.score).Average();
            lblAverage.Text = $"ממוצע ציונים: {avg}%";

            chartProgress.Series.Clear();
            chartProgress.ChartAreas[0].AxisX.LabelStyle.Angle = 0;
            chartProgress.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartProgress.ChartAreas[0].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            chartProgress.ChartAreas[0].AxisX.Interval = 1;

            Series series = new Series("ציונים");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series["PointWidth"] = "0.6";

            for (int i = 0; i < data.Count; i++)
            {
                string label = data[i].date.ToString("dd/MM");
                series.Points.AddXY(label, data[i].score);
            }

            chartProgress.Series.Add(series);

        }

        private void chartProgress_Click(object sender, EventArgs e)
        {

        }
    }
}
