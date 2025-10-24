using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    public abstract class Exam
    {
        public int Time {  get; set; }
        public int NumberQuestion {  get; set; }
        public Question[] Questions{ get; set; }
        public Exam(int time,int numOfQuestions)
        {
            Time = time;
            NumberQuestion = numOfQuestions;
            Questions = new Question[numOfQuestions];
        }
        public abstract void ShowExam();
    }
}
