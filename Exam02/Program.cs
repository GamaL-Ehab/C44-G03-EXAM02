using Exam02.Answers;
using Exam02.Exams;
using Exam02.Questions;

namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1,"Subject1");

            int type, time, numOfQuestions, qType, qMark, ansId;
            string qBody;
            Question[] questions;

            Console.WriteLine("Choose Exam Type (1- Final Exam. | 2- Practical Exam.)");
            while (!int.TryParse(Console.ReadLine(), out type) || type < 1 || type > 2)
                Console.WriteLine("Invalid Exam Type (1- Final Exam. | 2- Practical Exam.)");

            Console.WriteLine("Enter Exam Time Between (30min - 120min): ");
            while (!int.TryParse(Console.ReadLine(), out time) || time < 30 || time > 120)
                Console.WriteLine("Invalid Exam Time.");

            Console.WriteLine("Enter Number Of Questions: ");
            while (!int.TryParse(Console.ReadLine(), out numOfQuestions))
                Console.WriteLine("Invalid Number.");

            questions = new Question[numOfQuestions];
            

            for (int i = 0; i < numOfQuestions; i++)
            {
                if (type == 1)
                {
                    Console.Clear();
                    Console.WriteLine($"Question {i+1}:");
                    Console.WriteLine("Choose Question Type (1- McQ | 2- T/F):");
                    while (!int.TryParse(Console.ReadLine(), out qType) || qType < 1 || qType > 2)
                        Console.WriteLine("Invalid Question Type (1- McQ | 2- T/F)");

                    Console.WriteLine("Enter The Question Body:");
                    qBody = Console.ReadLine();

                    Console.WriteLine("Enter The Question Mark:");
                    while (!int.TryParse(Console.ReadLine(), out qMark))
                        Console.WriteLine("Invalid Number.");

                    if (qType == 1)
                    {
                        Answer[] answers = new Answer[3];
                        for (int j = 0; j < answers.Length; j++)
                        {
                            Console.WriteLine($"Enter Answer Number {j + 1}: ");
                            answers[j] = new Answer(j + 1, Console.ReadLine());
                        }

                        Console.WriteLine("Enter The Right Answer Id: ");
                        while (!int.TryParse(Console.ReadLine(), out ansId) || ansId < 1 || ansId > 3)
                            Console.WriteLine("Invalid Id.");

                        Question mcq = new McqQuestion($"Q{i + 1}", qBody, qMark, answers, ansId);
                        questions[i] = mcq;
                    }
                    else if (qType == 2)
                    {
                        Console.WriteLine("Enter The Right Answer Id: ");
                        while (!int.TryParse(Console.ReadLine(), out ansId) || ansId < 1 || ansId > 2)
                            Console.WriteLine("Invalid Id.");

                        Question tf = new TFQuestion($"Q{i + 1}", qBody, qMark, [new Answer(1, "True"), new Answer(2, "False")], ansId);
                        questions[i] = tf;
                    }

                    
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine($"Question {i + 1}:");
                    Console.WriteLine("Enter The Question Body:");
                    qBody = Console.ReadLine();

                    Console.WriteLine("Enter The Question Mark:");
                    qMark = int.Parse(Console.ReadLine());

                    Answer[] answers = new Answer[3];
                    for (int j = 0; j < answers.Length; j++)
                    {
                        Console.WriteLine($"Enter Answer Number {j + 1}: ");
                        answers[j] = new Answer(j + 1, Console.ReadLine());
                    }

                    Console.WriteLine("Enter The Right Answer Id: ");
                    while (!int.TryParse(Console.ReadLine(), out ansId) || ansId < 1 || ansId > 3)
                        Console.WriteLine("Invalid Id.");

                    Question mcq = new McqQuestion($"Q{i + 1}", qBody, qMark, answers, ansId);
                    questions[i] = mcq;
                }
            }

            Console.Clear();

            int start;
            Console.WriteLine("Do You Want To Start The Exam? (1. Yes | 2. No)");
            while (!int.TryParse(Console.ReadLine(), out start) || start < 1 || start > 2)
                Console.WriteLine("Invalid Input.");

            if(start == 1)
            {
                
                subject.CreateExam(type, time, numOfQuestions, questions);
            }
        }
    }
}
