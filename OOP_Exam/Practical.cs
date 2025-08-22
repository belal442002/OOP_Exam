using OOP_Exam.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Practical : Exam
    {
        private int counter = 1;
        private string setQuestionBody(int questionNumber)
        {
            Console.WriteLine($"{QuestionType.MCQ} Question, #{questionNumber}");
            Console.WriteLine("Enter Question Body");
            Console.Write("Question Body: ");
            string? questionBody = Console.ReadLine();

            while (questionBody is null)
            {
                Console.WriteLine("Question Body Can't be null");
                Console.WriteLine("Enter Question Body");
                Console.Write("Question Body: ");
                questionBody = Console.ReadLine();
            }
            return questionBody;
        }
        private Question setQuestion(string questionBody, int questionId, int questionMark)
        {
            return new Question()
            {
                ID = questionId,
                Body = questionBody,
                QuestionType = QuestionType.MCQ,
                Mark = questionMark,
                Answers = new Answer[3]
            };
        }
        private int setMark()
        {
            Console.WriteLine("Enter Question Mark");
            bool intParsed = int.TryParse(Console.ReadLine(), out int mark);

            while (!intParsed || mark <= 0)
            {
                Console.WriteLine("mark must be an integer number and greater than 0");
                intParsed = int.TryParse(Console.ReadLine(), out mark);
            }
            return mark;
        }
        private int setCorrectAnswer(Answer[] answers, QuestionType questionType)
        {
            if (answers.Length > 1 && questionType.Equals(QuestionType.MCQ))
            {
                Console.WriteLine("Enter The Right Answer Id (1, 2, 3)");
                bool intParesd = int.TryParse(Console.ReadLine(), out int answerId);

                while (!intParesd || !(new int[3] { 1, 2, 3 }.Contains(answerId)))
                {
                    Console.WriteLine("Wrong Answer Id");
                    Console.WriteLine("Enter The Right Answer Id (1, 2, 3)");
                    intParesd = int.TryParse(Console.ReadLine(), out answerId);
                }

                answers[answerId-1].setAnswer_TF(true);
                return answerId;
            }

            else
            {
                throw new Exception("Something went wrong while setting the correct answerId ");
            }
        }
        public override void setQuestions()
        {
            Console.Clear();
            int questionId = this.counter++;
            this.Questions = new Question[NumberOfQuestions];

            for (int i = 0; i < this.NumberOfQuestions; i++)
            {
                int questionNumber = i + 1;
                string questionBody = setQuestionBody(questionNumber);
                int mark = setMark();

                Questions[i] = setQuestion(questionBody: questionBody,
                                           questionId: questionId,
                                           questionMark: mark);


                if (Questions[i].Answers == null)
                    throw new Exception("Something went wrong while setting the answers of the question");

                // set answers for each question
                Console.WriteLine("Choices of question");
                for (int j = 0; j < Questions[i].Answers?.Length; j++)
                {
                    Questions[i].Answers[j] = new Answer();
                    Questions[i]!.Answers[j]!.setId(j + 1);
                    Questions[i]!.Answers[j]!.setText(j + 1);
                }

                this.Questions[i].CorrectAnswer =
                setCorrectAnswer(this.Questions[i].Answers!, Questions[i].QuestionType);
                Console.Clear();
            }
        } 
    }
}
