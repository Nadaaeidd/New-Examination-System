using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system
{
    internal abstract class QuestionBase
    {
        public int Id { get; set; }
    
        public string Body { get; set; }
        public string Mark { get; set; }
        //public AnswerList AnswerList { get; set; }
        public QuestionBase(int _id,string _body,string _mark )//, AnswerList _answerlist)
        {
            Id = _id;
            Body= _body;
            Mark= _mark;
            //AnswerList= _answerlist;
        }
       
       
       
    }
    internal class TrueFalseQuestion: QuestionBase
    {

        public TrueFalseQuestion(int _id,  string _body, string _mark) : base(_id,  _body, _mark)
        {
           
        }

       
        public override string ToString()
        {
            Console.WriteLine();
            return $"Quetion : {Id} -- Question is: {Body} -- Mark: {Mark} -- (True/False)  ";

        }
        public override bool Equals(object? obj)
        {
            TrueFalseQuestion q = obj as TrueFalseQuestion;
            if (q == null) return false;
            if (this.GetType() != q.GetType()) return false;
            return q.Id == this.Id && q.Body == this.Body && q.Mark == this.Mark;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Body, Mark);
        }

    }
    internal class ChooseOneQuestion : QuestionBase
    {

        public ChooseOneQuestion(int _id, string _body, string _mark) : base(_id,  _body, _mark)
        {

        }
        public override string ToString()
        {
            Console.WriteLine();
            return $"Quetion : {Id} -- Question is: {Body} -- Mark: {Mark} -- (True/False)  ";

        }
        public override bool Equals(object? obj)
        {
            ChooseOneQuestion q = obj as ChooseOneQuestion;
            if (q == null) return false;
            if (this.GetType() != q.GetType()) return false;
            return q.Id == this.Id && q.Body == this.Body && q.Mark == this.Mark;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Body, Mark);
        }
    }
    internal class ChooseAllQuestion : QuestionBase
    {

        public ChooseAllQuestion(int _id, string _body, string _mark) : base(_id, _body, _mark)
        {

        }

     
        public override string ToString()
        {
            Console.WriteLine();
            return $"Quetion : {Id} -- Question is: {Body} -- Mark: {Mark} -- (Choose All)  ";
            
        }
        public override bool Equals(object? obj)
        {
            ChooseAllQuestion q= obj as ChooseAllQuestion;
            if (q == null) return false;
            if(this.GetType()!=q.GetType()) return false;
            return q.Id==this.Id && q.Body==this.Body && q.Mark==this.Mark;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Body, Mark);
        }
    }
}
