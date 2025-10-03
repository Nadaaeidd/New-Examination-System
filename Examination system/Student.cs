using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Student(int _id,string _name)
        {
            Id = _id;
            Name = _name;
        }
        public void EnrollExam(Exam exam)
        {
            Console.WriteLine($"{Name }enroll on exam............");
            exam.ExamFired += StartedExam;
            exam.Examfinished += FinishedExam;
            exam.ExamWaiting += WaitingExam;

        }
        public void StartedExam(object o ,EventArgs args) {
            Exam exam = (Exam)o;
            Console.WriteLine($"{Name} is taking {exam.Subject}'s exam Now .........");
        }
        public void WaitingExam(object o, EventArgs args)
        {
            Exam exam = (Exam)o;
            Console.WriteLine($"{Name} is waiting for {exam.Subject}'s exam to start...");
        }
        public void FinishedExam(object o, EventArgs args)
        {
            Exam exam = (Exam)o;
            Console.WriteLine($"{Name} is finished {exam.Subject}'s exam Now.........");
        }
    }
}
