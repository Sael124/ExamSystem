using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ExamSystem
{
    public partial class AddQuestionForm : Form
    {
        public AddQuestionForm()
        {
            InitializeComponent();

            // ערכים לתשובה נכונה
            cmbCorrectAnswer.Items.Add("A");
            cmbCorrectAnswer.Items.Add("B");
            cmbCorrectAnswer.Items.Add("C");
            cmbCorrectAnswer.Items.Add("D");
            cmbCorrectAnswer.DropDownStyle = ComboBoxStyle.DropDownList;

            // ערכים לרמת קושי
            cmbDifficulty.Items.Add("קל");
            cmbDifficulty.Items.Add("בינוני");
            cmbDifficulty.Items.Add("קשה");
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbQuestionType.Items.Add("רב-ברירה");
            cmbQuestionType.Items.Add("נכון/לא נכון");
            cmbQuestionType.Items.Add("השלמת משפטים");
            cmbQuestionType.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            // קריאת ערכים מהשדות
            string question = txtQuestionText.Text.Trim();
            string a = txtAnswerA.Text.Trim();
            string b = txtAnswerB.Text.Trim();
            string c = txtAnswerC.Text.Trim();
            string d = txtAnswerD.Text.Trim();
            string correct = cmbCorrectAnswer.SelectedItem?.ToString() ?? "";
            string category = txtCategory.Text.Trim();
            string difficulty = cmbDifficulty.SelectedItem?.ToString() ?? "";

            // בדיקה בסיסית
            if (string.IsNullOrEmpty(question) || string.IsNullOrEmpty(a) || string.IsNullOrEmpty(correct) ||
                string.IsNullOrEmpty(category) || string.IsNullOrEmpty(difficulty))
            {
                MessageBox.Show("אנא מלא את כל השדות הדרושים.");
                return;
            }

            string line = $"{question},{a},{b},{c},{d},{correct},{category},{difficulty}";

            string filePath = "questions.csv";
            var lines = File.Exists(filePath) ? File.ReadAllLines(filePath).ToList() : new List<string>();

            // אם הקובץ ריק – נוסיף כותרת
            if (lines.Count == 0)
            {
                lines.Add("QuestionText,AnswerA,AnswerB,AnswerC,AnswerD,CorrectAnswer,Category,Difficulty");
            }

            if (currentEditIndex == -1)
            {
                // הוספה חדשה
                lines.Add(line);
                MessageBox.Show("השאלה נוספה בהצלחה.");
            }
            else
            {
                // עריכת שאלה קיימת
                lines[currentEditIndex] = line;
                currentEditIndex = -1;
                btnSaveQuestion.Text = "הוסף שאלה";
                MessageBox.Show("השאלה עודכנה בהצלחה.");
            }

            // כתיבה לקובץ
            File.WriteAllLines(filePath, lines, Encoding.UTF8);


            ClearFields(); // איפוס שדות
        }
        private void ClearFields()
        {
            txtQuestionText.Clear();
            txtAnswerA.Clear();
            txtAnswerB.Clear();
            txtAnswerC.Clear();
            txtAnswerD.Clear();
            cmbCorrectAnswer.SelectedIndex = -1;
            txtCategory.Clear();
            cmbDifficulty.SelectedIndex = -1;
        }


        private void cmbQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cmbQuestionType.SelectedItem.ToString();

            if (selected == "רב-ברירה")
            {
                txtAnswerA.Enabled = true;
                txtAnswerB.Enabled = true;
                txtAnswerC.Enabled = true;
                txtAnswerD.Enabled = true;
                cmbCorrectAnswer.Enabled = true;
            }
            else if (selected == "נכון/לא נכון")
            {
                txtAnswerA.Text = "נכון";
                txtAnswerB.Text = "לא נכון";

                txtAnswerA.Enabled = false;
                txtAnswerB.Enabled = false;
                txtAnswerC.Enabled = false;
                txtAnswerD.Enabled = false;

                cmbCorrectAnswer.Items.Clear();
                cmbCorrectAnswer.Items.Add("A");
                cmbCorrectAnswer.Items.Add("B");
                cmbCorrectAnswer.SelectedIndex = 0;
            }
            else if (selected == "השלמת משפטים")
            {
                txtAnswerA.Enabled = true;
                txtAnswerB.Enabled = false;
                txtAnswerC.Enabled = false;
                txtAnswerD.Enabled = false;

                cmbCorrectAnswer.Items.Clear();
                cmbCorrectAnswer.Items.Add("A");
                cmbCorrectAnswer.SelectedIndex = 0;
            }
        }

        private int currentEditIndex = -1;

        private void btnManageQuestions_Click(object sender, EventArgs e)
        {
            ManageQuestionsForm mForm = new ManageQuestionsForm();
            if (mForm.ShowDialog() == DialogResult.OK)
            {
                var data = mForm.SelectedQuestionLine;
                if (data != null)
                {
                    txtQuestionText.Text = data[0];
                    txtAnswerA.Text = data[1];
                    txtAnswerB.Text = data[2];
                    txtAnswerC.Text = data[3];
                    txtAnswerD.Text = data[4];
                    cmbCorrectAnswer.SelectedItem = data[5];
                    txtCategory.Text = data[6];
                    cmbDifficulty.SelectedItem = data[7];

                    currentEditIndex = mForm.SelectedLineIndex + 1; // +1 בגלל כותרת
                    btnSaveQuestion.Text = "שמור שינויים";
                }
            }
        }
    }
}
