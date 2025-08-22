using OOP_Exam.enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal abstract class Exam
    {
        public int ID { get; set; }
        public ExamType ExamType { get; set; }
        public Question[]? Questions { get; set; }
        public int NumberOfQuestions { get; set; }
        public int Time { get; set; }

        public void setExamTime()
        {
            Console.WriteLine("Please Enter the Time for the Exam From (30 min to 180 min)");
            bool minParsed = int.TryParse(Console.ReadLine(), out int min);

            while (!minParsed || (min < 30 || min > 180))
            {
                Console.WriteLine("Wrong Time value");
                Console.WriteLine("Please Enter the Time for the Exam From (30 min to 180 min)");
                minParsed = int.TryParse(Console.ReadLine(), out min);
            }
            this.Time = min;
        }
        public void setNumberOfQuestions() 
        {
            Console.WriteLine("Enter Number of Questions");
            bool intParsed = int.TryParse(Console.ReadLine(), out int numOfQ);

            while(!intParsed || numOfQ <= 0)
            {
                Console.WriteLine("Wrong format, please enter an integer > 0.");
                Console.WriteLine("Enter Number of Questions");
                intParsed = int.TryParse(Console.ReadLine(), out numOfQ);
            }

            this.NumberOfQuestions = numOfQ;
        }
        public void solveQuestions()
        {
            if (this.Questions == null || this.Questions.Length == 0)
                throw new Exception("No Questions to solve");

            string studentResult = string.Empty;
            int counter = 1;

            Stopwatch sw = Stopwatch.StartNew();
            foreach (Question question in this.Questions)
            {
                Console.WriteLine($"{question.QuestionType} Question\tMark: {question.Mark}\n");
                Console.WriteLine(question);

                bool intParsed = int.TryParse(Console.ReadLine(), out int answerId);

                while (!intParsed &&
                    question.QuestionType.Equals(QuestionType.MCQ) &&
                    !(new int[3] { 1, 2, 3 }.Contains(answerId)))
                {
                    Console.WriteLine("Wrong Choice");
                    Console.WriteLine("Enter the rigth answer id (1 | 2 | 3)");
                    intParsed = int.TryParse(Console.ReadLine(), out answerId);
                }
                while (!intParsed &&
                    question.QuestionType.Equals(QuestionType.TrueOrFalse) &&
                    !(new int[2] { 1, 2 }.Contains(answerId)))
                {
                    Console.WriteLine("Wrong Choice");
                    Console.WriteLine("Enter the right answer id (1 For True | 2 For False)");
                    intParsed = int.TryParse(Console.ReadLine(), out answerId);
                }

                studentResult += $"{counter++}- {question.Body}\n" +
                                $"Your Answer: {(question.QuestionType.Equals(QuestionType.MCQ) ? $"{question.Answers![answerId - 1].text}" : (answerId == 1 ? $"{true}" : $"{false}"))}\n" +
                                $"Correct Answer: {(question.QuestionType.Equals(QuestionType.MCQ) ? $"{question.Answers![question.CorrectAnswer - 1].text}" : $"{question.Answers![0].Answer_TF}")}\n";

                if (this.GetType() == typeof(Final))
                {
                    studentResult += $"Mark of This Question: {(question.QuestionType.Equals(QuestionType.MCQ) ? (question.Answers[question.CorrectAnswer - 1].text == question.Answers[answerId - 1].text ? $"{question.Mark} Out Of {question.Mark}" : $"0 Out Of {question.Mark}") : (question.CorrectAnswer == answerId ? $"{question.Mark} Out Of {question.Mark}" : $"0 Out Of {question.Mark}"))}";

                }

                studentResult += "\n\n";
                Console.WriteLine("--------------------------------------------------------------------");
            }
            sw.Stop();
            studentResult += $"Time = {sw.Elapsed:hh\\:mm\\:ss\\.fff}";
            Console.Clear();
            Console.WriteLine("Result: ");
            Console.WriteLine(studentResult);
            Console.WriteLine("Thank You");
        }
        public abstract void setQuestions();
        
    }
}
