using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    internal class PractiocalExam : Exam
    {
        public PractiocalExam(int time ,int numOfQuestions):base(time,numOfQuestions)
        {
        }
        public override void ShowExam()
        {
            for (int i = 0; i <NumberQuestion; i++)
            {
                Questions[i].ShowQuestion();
                Console.Write("Enter your answer: ");
                int answerId = int.Parse(Console.ReadLine());
                
            }

            Console.WriteLine("\nCorrect Answers:");
            foreach (var q in Questions)
            {
                Console.WriteLine($"{q.Body}  Correct: {q.Correct.AnswerText}");
            }

        }
    }
}
