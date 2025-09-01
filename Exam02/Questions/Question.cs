using Exam02.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Questions
{
    public abstract class Question
    {
        public string QuestionHeader { get; set; }

        public string QuestionBody { get; set; }

        public int QuestionMark { get; set; }

        public Answer[] AnswerList { get; set; }

        public int RightAnswerId { get; set; }

        protected Question(string questionHeader, string questionBody, int questionMark, Answer[] answerList, int rightAnswerId)
        {
            QuestionHeader = questionHeader;
            QuestionBody = questionBody;
            QuestionMark = questionMark;
            AnswerList = answerList;
            RightAnswerId = rightAnswerId;
        }

        public override string ToString()
        {
            return $"{QuestionHeader}: {QuestionBody}  (Mark:{QuestionMark})";
        }
    }
}
