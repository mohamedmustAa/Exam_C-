using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_C_
{
    internal class Subject
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public Exam ex {  get; set; }
        public Subject(int id,string name) {
            ID = id;
            Name = name;
        }
        public void CreateExam(Exam exam) {
            ex = exam;
        }
        public override string ToString()
        {
            return $"Subject: {Name} (ID: {ID})";
        }
    }
}
