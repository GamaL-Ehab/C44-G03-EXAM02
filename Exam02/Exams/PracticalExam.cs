using Exam02.Answers;
using Exam02.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int examTime, int numOfQuestions, Question[] questions) : base(examTime, numOfQuestions, questions)
        {
            ShowExam();
        }
    }
}
