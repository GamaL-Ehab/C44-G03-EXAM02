using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    internal class McqQuestion : Question
    {
        public McqQuestion(string questionHeader, string questionBody, int questionMark, Answer[] answerList, int rightAnswerId) : base(questionHeader, questionBody, questionMark, answerList, rightAnswerId)
        {
        }
    }
}
