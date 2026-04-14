using System;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ExamSystem
{
    public partial class ExamPreviewForm : Form
    {
        private string filePath;
        public ExamPreviewForm(string path)
        {
            InitializeComponent();
            filePath = path;
        }

        private void ExamPreviewForm_Load(object sender, EventArgs e)
        {
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0) return;

            string[] headers = lines[0].Split(',');
            foreach (var h in headers)
                dgvPreview.Columns.Add(h, h);

            for (int i = 1; i < lines.Length; i++)
            {
                dgvPreview.Rows.Add(lines[i].Split(','));
            }
        }
    }
}
