using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _1._6
{
    internal class Student
    { 
        
            public string Name { get; set; }
            public double AverageGrade { get; set; }

            public Student(string name, double averageGrade)
            {
                Name = name;
                AverageGrade = averageGrade;
            } 
}
