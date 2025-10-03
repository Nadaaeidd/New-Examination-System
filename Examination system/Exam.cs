using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Examination_system
{
    internal class Exam:IComparable
    {
        public DateTime StartDate { get; set; }= DateTime.Now;
        public DateTime EndDate =>StartDate.AddHours(1);
        public int NumberOfQuestions { get; set; }
        public Dictionary<QuestionBase, Answer> QandA { get; set; }=new Dictionary<QuestionBase, Answer>();

        public event EventHandler ExamFired;
        public event EventHandler Examfinished;
        public event EventHandler ExamWaiting;


        public Subject Subject {  get; set; }
        public string ExamType { get; set; }
       
        public Exam(int _numberOfQuestions,Dictionary<QuestionBase, Answer>_qa, Subject _subject,string _examType)
        {
            NumberOfQuestions = _numberOfQuestions;
            QandA = _qa;
            Subject = _subject;
            ExamType = _examType;
        }
        public void ExamStarted()
        {
            Console.WriteLine("Exam Started.........");
            ExamFired?.Invoke(this,EventArgs.Empty);
        }
        public void ExamFinished()
        {
            Console.WriteLine("Exam Finished.........");
            Examfinished?.Invoke(this, EventArgs.Empty);
        }
        public void ExamWatinig()
        {
            Console.WriteLine("Exam Watinig.........");
            ExamWaiting?.Invoke(this, EventArgs.Empty);
        }
        void PrintExamFormat()
        {
            Console.WriteLine($"Exam starts at ({StartDate})-----Ends at ({EndDate})-----Total Quetion Number: {NumberOfQuestions}--Subject:{Subject.Name}");
            Console.WriteLine("             -----------------------------------------------------------------------------------            ");
            Console.WriteLine();
            foreach (var item in QandA)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value);
            }
        }
        void PrintExamFormat(List<string> answers)
        {
            Console.WriteLine($"Exam starts at ({StartDate})--------Ends at ({EndDate})--------Total Quetion Number: {NumberOfQuestions}--Subject:{Subject.Name}");
            Console.WriteLine("             -----------------------------------------------------------------------------------            ");
            Console.WriteLine();
            int counter = 0;
            foreach (var item in QandA)
            {
                Console.WriteLine($"{item.Key}Correct Answer--{answers[counter++]}");
                Console.WriteLine(item.Value);
            }
        }
        public void ShowFinalExam()
        {
            PrintExamFormat();
        }
        public void ShowPracticeExam(List<string> ans)
        {
            PrintExamFormat();
            Console.WriteLine("Do you want to see the answers ?  Y/N");
            if( char.TryParse(Console.ReadLine(), out char answer))
            {
                answer=char.ToUpper(answer);
                if (answer == 'Y')
                {
                    Console.Clear();
                    PrintExamFormat(ans);
                }


            }
            else
            {
                Console.WriteLine("Invalid Data...Please try Again");
            }


        }
       
        public override string ToString()
        {
            return $"{StartDate}--{EndDate}--Number Of Questions {NumberOfQuestions}--Subject:{Subject.Name}";
        }
        public override bool Equals(object? obj)
        {
            Exam q = obj as Exam;
            if (q == null) return false;
            if (this.GetType() != q.GetType()) return false;
            return q.StartDate == this.StartDate && q.EndDate == this.EndDate && q.Subject == this.Subject;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(StartDate, EndDate, NumberOfQuestions, Subject);
   
        }

        public int CompareTo(object? obj)
        {
            var ex=obj as Exam;
            if (ex == null) return 1;
            return this.NumberOfQuestions.CompareTo(ex.NumberOfQuestions);
        }
    }
}
