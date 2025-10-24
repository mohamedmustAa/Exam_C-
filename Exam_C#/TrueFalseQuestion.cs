using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    internal class TrueFalseQuestion:Question
    {
        public TrueFalseQuestion(string header,string body,double mark , Answer rightAnswer) :base(header,body,mark ){

            Answers = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
            Correct = rightAnswer;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"TrueFalseQuestion");
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"{Body}");
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    };


}
