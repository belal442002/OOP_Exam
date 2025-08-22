using OOP_Exam.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Subject
    {
        static int Count = 0;
        public int ID { get; set; }
        public string? Name { get; set; }
        public Exam? Exam { get; set; }

        private void setSubjectId()
        {
            Subject.Count++;
            this.ID = Count;
        }
        private void setSubjectName()
        {
            Console.Write("Enter subjectName: ");
            string? name = Console.ReadLine();

            while (name is null)
            {
                Console.WriteLine("Name of the subject can't be null");
                Console.Write("Enter subjectName: ");
                name = Console.ReadLine();
            }

            this.Name = name;
            Console.Clear();
        }
        private ExamType setExamType()
        {
            Console.WriteLine("Please Enter the type of the Exam (1 for Practical | 2 for Final)");
            bool intParsed = int.TryParse(Console.ReadLine(), out int examNum);

            while (!intParsed || (examNum != 1 && examNum != 2))
            {
                Console.Clear();
                Console.WriteLine("Wrong Exam type");
                Console.WriteLine("Please Enter the type of the Exam (1 for Practical | 2 for Final)");
                intParsed = int.TryParse(Console.ReadLine(), out examNum);
            }

            return examNum switch
            {
                1 => ExamType.Practical,
                2 => ExamType.Final,
                _ => throw new Exception("Somthing went wrong while setting the type of the exam")
            };
        }
        private void setExam()
        {

            ExamType examType = setExamType();
            
            this.Exam = examType switch
            {
                ExamType.Practical =>
                new Practical() { ID = 1, ExamType = examType },

                ExamType.Final =>
                new Final() { ID = 1, ExamType = examType },

                _ => throw new Exception("Something went wrong while setting the exam")
            };

            Exam.setExamTime();
            Exam.setNumberOfQuestions();
            Exam.setQuestions();
        }
        public void createExam() 
        {
            setSubjectId();
            setSubjectName();
            setExam();
        }
        public void takeExam()
        {
            Console.WriteLine("Do you want to start Exame (Y | N)");
            string? res = Console.ReadLine();
            while(res is null ||
                !(new List<string> {"Y", "N"}.Contains(res, StringComparer.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Do you want to start Exame (Y | N)");
                res = Console.ReadLine();
            }
            if(res.Equals("Y", StringComparison.OrdinalIgnoreCase)) Exam!.solveQuestions();
        }
    }
}
