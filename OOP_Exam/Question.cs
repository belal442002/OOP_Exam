using OOP_Exam.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Question
    {
        public int ID { get; set; }
        public string? Body { get; set; }
        public double Mark { get; set; }
        public QuestionType QuestionType { get; set; }
        public Answer[]? Answers { get; set; }
        public int CorrectAnswer { get; set; }

        public override string ToString()
        {
            string result = $"{this.Body}\n\n";

            if(QuestionType.Equals(QuestionType.MCQ))
            {
                int counter = 1;
                foreach(Answer answer in this.Answers ?? new Answer[0])
                {
                    result += $"{counter++}- {answer.text}\n";
                }
            }

            result = result + (this.QuestionType.Equals(QuestionType.MCQ) ?
                             "Enter the rigth answer id (1 | 2 | 3)" :
                             "Enter the right answer id (1 For True | 2 For False)");

            return result;
        }
        
    }
}
