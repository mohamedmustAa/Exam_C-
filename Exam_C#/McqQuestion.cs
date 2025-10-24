using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    internal class McqQuestion : Question
    {
        public McqQuestion(string header ,string body,double mark, Answer[] answers,Answer rightAnswer) :base(header,body,mark) {
            Answers = answers;
            Correct= rightAnswer;
        }
        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header}");
            Console.WriteLine($"{Body}");
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
                Console.WriteLine(ans); 
        }
    }
}
