using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public static class ScoreHelper
    {
        public static int CalculatePercentage(int correct, int total)
        {
            if (total <= 0) return 0;
            return (int)((double)correct / total * 100);
        }
    }

}
