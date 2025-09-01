using Exam02.Exams;
using Exam02.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    public class Subject
    {
        public int SubjectId { get; set; }

        public string SubjectName { get; set; }

        public Exam SubjectExam { get; set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }

        public Exam CreateExam(int type, int examTime, int numOfQuestions, Question[] questions)
        {
            if (type == 1)
            {
                return SubjectExam = new FinalExam(examTime, numOfQuestions, questions);
            }

            return SubjectExam = new PracticalExam(examTime, numOfQuestions, questions);

        }
    }
}
