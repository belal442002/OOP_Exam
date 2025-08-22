using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Answer
    {
        public int Id { get; set; }
        public string? text { get; set; }
        public bool Answer_TF { get; set; } = false;

        public void setId(int id)
        {
            Id = id;
        }

        public void setText(int choiceNumber)
        {
            Console.WriteLine($"Please Enter Choice number {choiceNumber}");
            string? choice = Console.ReadLine();

            while(choice is null)
            {
                Console.WriteLine($"Answer or Choice Can't be null or Empty");
                Console.WriteLine($"Please Enter Choice number {choiceNumber}");
                choice = Console.ReadLine();
            }

            text = choice;
        }

        public void setAnswer_TF(bool TOrF)
        {
            Answer_TF = TOrF;
        }
    }
}
