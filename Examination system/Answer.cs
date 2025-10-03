using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system
{
    internal abstract class Answer
    {
        public int  Id { get; set; }
        

    }
    internal class AnswerTrueFalse : Answer
    {
        
        public override string ToString()
        {
            return $"1)True\n2)False";
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            var a=obj as AnswerTrueFalse;
            
            if(this.GetType()!=a.GetType()) return false;
            return a.Id == Id ;
        }
        public override int GetHashCode() {
        
            return HashCode.Combine(Id);
        }
    }
    internal class AnswerChooseAll : Answer
    {
        List<string> answers=new List<string>();
        public AnswerChooseAll(List<string>_ans)
        {
            answers = _ans;
            
        }
       
        public override string ToString()
        {
            string re = "";
            int counter = 0;
         
            foreach (var answer in answers)
            {
                re += $"{++counter}--{answer}\t \t";
                
            }
            
            return re;
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            var a = obj as AnswerChooseAll;

            if (this.GetType() != a.GetType()) return false;
            return a.Id == Id;
        }
        public override int GetHashCode()
        {

            return HashCode.Combine(Id);
        }
    }
    internal class AnswerChooseOne : Answer
    {
        List<string> answers = new List<string>();
        public AnswerChooseOne(List<string> _ans)
        {
            answers = _ans;
        }
      
        public override string ToString()
        {
            string re = "";
            int counter = 0;

            foreach (var answer in answers)
            {
                re += $"{++counter}--{answer}\t \t";

            }

            return re;
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            var a = obj as AnswerChooseOne;

            if (this.GetType() != a.GetType()) return false;
            return a.Id == Id;
        }
        public override int GetHashCode()
        {

            return HashCode.Combine(Id);
        }
    }

}
