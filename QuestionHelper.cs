using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public static class QuestionHelper
    {
        public static bool IsValidQuestion(string text, string a, string b, string c, string d, string correct, string category, string difficulty)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b) ||
                string.IsNullOrEmpty(c) || string.IsNullOrEmpty(d) || string.IsNullOrEmpty(correct) ||
                string.IsNullOrEmpty(category) || string.IsNullOrEmpty(difficulty))
                return false;

            if (!(correct == "A" || correct == "B" || correct == "C" || correct == "D"))
                return false;

            return true;
        }
    }
}
