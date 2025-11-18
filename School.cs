using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._6
{
    internal class School
    { 
            public string Name { get; set; }
            public List<Student> Students { get; set; }

            public School(string name)
            {
                Name = name;
                Students = new List<Student>();
            }
            public List<Student> Analyze(Func<Student, bool> filter)
            {
            List<Student> res = new List<Student>();
            foreach (var student in Students)
            { if (filter(student)) 
                { res.Add(student); } }

            return res;
                 
            }
        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

    }
}
