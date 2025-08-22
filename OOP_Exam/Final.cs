using OOP_Exam.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Final : Exam
    {
        public double Grade { get; set; }
        private int counter = 1;
        private QuestionType setQuestionType(int questionNumber)
        {
            Console.WriteLine($"Enter type of Question #{questionNumber} (1 For MCQ | 2 For True or Flase)");
            bool questionTypeParsed = int.TryParse(Console.ReadLine(), out int questionType);
            while (!questionTypeParsed || (questionType != 1 && questionType != 2))
            {
                Console.WriteLine("Question type Choice is wrong");
                Console.WriteLine($"Enter type of Question #{questionNumber}(1 For MCQ | 2 For True or Flase)");
                questionTypeParsed = int.TryParse(Console.ReadLine(), out questionType);
            }
            return questionType switch
            {
                1 => QuestionType.MCQ,
                2 => QuestionType.TrueOrFalse,
                _ => throw new Exception("Something went wrong while setting the question type")
            };
        }
        private string setQuestionBody(QuestionType questionType, int questionNumber)
        {
            Console.WriteLine($"{questionType} Question, #{questionNumber}");
            Console.WriteLine("Enter Question Body");
            Console.Write("Question Body: ");
            string? questionBody = Console.ReadLine();

            while(questionBody is null)
            {
                Console.WriteLine("Question Body Can't be null");
                Console.WriteLine("Enter Question Body");
                Console.Write("Question Body: ");
                questionBody = Console.ReadLine();
            }
            return questionBody;
        }
        private Question setQuestion(string questionBody, QuestionType questionType, int questionId, int questionMark)
        {
            return new Question()
            {
                ID = questionId,
                Body = questionBody,
                QuestionType = questionType,
                Mark = questionMark,
                Answers = questionType.Equals(QuestionType.MCQ)
                                      ? new Answer[3] : new Answer[1]
            };
        }
        private int setMark()
        {
            Console.WriteLine("Enter Question Mark");
            bool intParsed = int.TryParse(Console.ReadLine(), out int mark);

            while(!intParsed || mark <= 0)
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

                while(!intParesd  || !(new int[3] { 1, 2, 3}.Contains(answerId)))
                {
                    Console.WriteLine("Wrong Answer Id");
                    Console.WriteLine("Enter The Right Answer Id (1, 2, 3)");
                    intParesd = int.TryParse(Console.ReadLine(), out answerId);
                }

                answers[answerId-1].setAnswer_TF(true);
                return answerId;
            }
            else if(answers.Length == 1 && questionType.Equals(QuestionType.TrueOrFalse))
            {
                Console.WriteLine("Enter The Right Answer Id (1 For True | 2 For False)");
                bool intParesd = int.TryParse(Console.ReadLine(), out int answerId);

                while (!intParesd || !(new int[2] { 1, 2 }.Contains(answerId)))
                {
                    Console.WriteLine("Wrong Answer Id");
                    Console.WriteLine("Enter The Right Answer Id (1 For True | 2 For False)");
                    intParesd = int.TryParse(Console.ReadLine(), out answerId);
                }
                bool tOrF = answerId == 1 ? true : false;
                
                answers[0].setAnswer_TF(tOrF);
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
                QuestionType questionType = setQuestionType(questionNumber);
                string questionBody = setQuestionBody(questionType, questionNumber);
                int mark = setMark();

                Questions[i] = setQuestion(questionType: questionType,
                                           questionBody: questionBody,
                                           questionId: questionId,
                                           questionMark: mark);
                if (Questions[i].Answers == null)
                    throw new Exception("Something went wrong while setting the answers of the question");

                // set answers for each question
                if(questionType.Equals(QuestionType.MCQ))
                    Console.WriteLine("Choices of question");
                for (int j = 0; j < Questions[i].Answers?.Length; j++)
                {
                    Questions[i].Answers[j] = new Answer();
                    Questions[i]!.Answers[j]!.setId(j+1);
                    if(questionType.Equals(QuestionType.MCQ))
                        Questions[i]!.Answers[j]!.setText(j+1);
                }

                Questions[i].CorrectAnswer =
                setCorrectAnswer(this.Questions[i].Answers!, questionType);
                Console.Clear();
            } 
        }
    }
}
