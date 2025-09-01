using Exam02.Answers;
using Exam02.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02.Exams
{
    public abstract class Exam
    {
        public int ExamTime { get; set; }

        public int NumOfQuestions { get; set; }

        public Question[] Questions { get; set; }

        protected Exam(int examTime, int numOfQuestions, Question[] questions)
        {
            ExamTime = examTime;
            NumOfQuestions = numOfQuestions;
            Questions = questions;
        }

        public void ShowExam()
        {
            Console.Clear();
            int grade = 0, total = 0, i = 0, UA = 0;
            int[] userAnswers = new int[NumOfQuestions];
            DateTime startDate = DateTime.Now;

            foreach (Question question in Questions)
            {
                total += question.QuestionMark;
                Console.WriteLine(question);

                foreach (Answer answer in question.AnswerList)
                {
                    Console.WriteLine(answer);
                }

                Console.WriteLine("Enter The Correct Answer Id: ");
                while (!int.TryParse(Console.ReadLine(), out UA))
                    Console.WriteLine("Invalid Id");

                userAnswers[i] = UA;
                i++;

                if (UA == question.RightAnswerId)
                    grade += question.QuestionMark;
            }

            DateTime endDate = DateTime.Now;
            TimeSpan duration = endDate - startDate;

            Console.Clear();
            Console.WriteLine($"Your Grade = ({grade} / {total})");
            Console.WriteLine($"Duration = {duration}");
            ShowResult(userAnswers);
        }

        public void ShowResult(int[] userAns)
        {
            int i = 0;
            foreach (Question question in Questions)
            {
                Console.WriteLine(question);

                foreach (Answer answer in question.AnswerList)
                {
                    Console.WriteLine(answer);
                }

                Console.WriteLine($"Correct Answer => {question.AnswerList[question.RightAnswerId - 1]}");
                Console.WriteLine($"Your Answer => {question.AnswerList[userAns[i] - 1]}");
                i++;
            }
        }

    }
}
