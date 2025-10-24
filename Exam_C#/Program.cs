namespace Exam_C_
{
    #region Class_Answer 
    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }


        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }
    }
    #endregion
    #region Class_Question
    public abstract class Question  :ICloneable,IComparable<Question>
    {
        public string Header {  get; set; }
        public string Body {  get; set; }
        public double Mark {  get; set; }
        public Answer[] Answers { get; set; }
        public Answer Correct { get; set; }
        public Question(string header,string body,double mark) { 
            Header = header;
            Body = body;
            Mark = mark;
        }
        public abstract void ShowQuestion();
        public override string ToString()
        {
            return $"{Header}\n{Body}\nMark: {Mark}";
        }
        public object Clone() => this.MemberwiseClone();

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return this.Mark.CompareTo(other.Mark);
        }
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Subject s1 = new Subject(1, "C#");
            FinalExam f1 = new FinalExam(60, 2);
            f1.Questions[0] = new TrueFalseQuestion(
             "q1",
             "what is oop in c#",
             5, new Answer(1, "true"));
            f1.Questions[1]=new McqQuestion(
            "Q2",
            "Which of the following is a value type?",
            5,
            new Answer[]
            {
                new Answer(1, "Class"),
                new Answer(2, "Struct"),
                new Answer(3, "Interface")
            },
            new Answer(2, "Struct"));
            s1.CreateExam(f1);

            Console.WriteLine(s1);
            s1.ex.ShowExam();
        }
    }
}
