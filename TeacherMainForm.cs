using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamSystem
{
    public partial class TeacherMainForm : Form
    {
        public TeacherMainForm()
        {
            InitializeComponent();
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            AddQuestionForm addQuestionForm = new AddQuestionForm();
            addQuestionForm.ShowDialog();
        }

        private void btnGenerateExam_Click(object sender, EventArgs e)
        {
            CreateExamForm examForm = new CreateExamForm();
            examForm.ShowDialog();
        }

        private void TeacherMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnViewStudents_Click(object sender, EventArgs e)
        {
            StudentsAnalysisForm form = new StudentsAnalysisForm();
            form.ShowDialog();
        }

        private void btnViewStatistics_Click(object sender, EventArgs e)
        {
            StudentsStatisticsForm statsForm = new StudentsStatisticsForm();
            statsForm.ShowDialog();
        }
    }
}
