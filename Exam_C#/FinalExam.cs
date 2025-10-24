using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    internal class FinalExam:Exam
    {
        public FinalExam(int time,int numQuestion) : base(time ,numQuestion) { }

        public override void ShowExam()
        {
            double total = 0;
            double stdMark = 0;
            for (int i = 0; i < NumberQuestion; i++) {
                Questions[i].ShowQuestion();

                int answerId = int.Parse(Console.ReadLine());
                total += Questions[i].Mark;
                if (Questions[i].Correct.AnswerId == answerId)
                {
                    stdMark += Questions[i].Mark;
                }
            }
            Console.WriteLine($"\nYour Grade: {stdMark}/{total}");
            Console.WriteLine("\nCorrect Answers:");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.Body} Correct: {q.Correct.AnswerText}");
            }
        }
    }
}
