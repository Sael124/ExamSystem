using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ExamSystem
{
    public partial class ManageQuestionsForm : Form
    {
        public ManageQuestionsForm()
        {
            InitializeComponent();
        }

        public List<string> SelectedQuestionLine { get; private set; }
        public int SelectedLineIndex { get; private set; }

        private void btnEditQuestion_Click(object sender, EventArgs e)
        {
            if (dataGridQuestions.SelectedRows.Count == 0)
            {
                MessageBox.Show("יש לבחור שאלה לעריכה.");
                return;
            }

            SelectedQuestionLine = new List<string>();
            foreach (DataGridViewCell cell in dataGridQuestions.SelectedRows[0].Cells)
            {
                SelectedQuestionLine.Add(cell.Value?.ToString() ?? "");
            }

            SelectedLineIndex = dataGridQuestions.SelectedRows[0].Index;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ManageQuestionsForm_Load(object sender, EventArgs e)
        {
            string filePath = "questions.csv";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("קובץ השאלות לא נמצא.");
                return;
            }

            var lines = File.ReadAllLines(filePath);

            dataGridQuestions.Columns.Clear();
            dataGridQuestions.Rows.Clear();

            // כותרות מהשורה הראשונה
            string[] headers = lines[0].Split(',');
            foreach (string header in headers)
            {
                dataGridQuestions.Columns.Add(header, header);
            }

            // הוספת כל שורה לטבלה
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                dataGridQuestions.Rows.Add(values);
            }
        }

        private void btnDeleteQuestion_Click(object sender, EventArgs e)
        {
            if (dataGridQuestions.SelectedRows.Count == 0)
            {
                MessageBox.Show("יש לבחור שאלה למחיקה.");
                return;
            }

            // בקשת אישור
            DialogResult result = MessageBox.Show("האם אתה בטוח שברצונך למחוק את השאלה?", "אישור מחיקה", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            int selectedIndex = dataGridQuestions.SelectedRows[0].Index;

            var lines = File.ReadAllLines("questions.csv").ToList();

            // +1 בגלל שהשורה הראשונה היא כותרת
            if (selectedIndex + 1 >= lines.Count)
            {
                MessageBox.Show("אירעה שגיאה במחיקה.");
                return;
            }

            // מחיקת השאלה
            lines.RemoveAt(selectedIndex + 1);

            File.WriteAllLines("questions.csv", lines);
            MessageBox.Show("השאלה נמחקה בהצלחה.");

            // רענון הטבלה
            ManageQuestionsForm_Load(null, null);
        }
    }
}
