using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system
{
    internal class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Subject(int _id,string _name) {
            Id= _id;
            Name= _name;
        }
        public override string ToString()
        {
            return $"Id: {Id}--Name :{Name}";
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id,Name);
        }
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            var s= obj as Subject;
            if(this.GetHashCode() != s.GetHashCode()) return false;
            return Id==s.Id && Name==s.Name;
        }
    }
}
