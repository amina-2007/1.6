using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;

namespace _1._6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
         Ministry ministry = new Ministry();

            School school1 = new School("42");
            School school2 = new School("41");

            school1.AddStudent("Фыоово",5.0)
            school2.AddStudent("ваупа", 3.0)

                ministry.AddSchool(school1);
            ministry.AddSchool(school2);

            var honored = ministry.FilterHonors();
            var losered=ministry.FilterLoser();

            foreach (var stud in honored) {Console.WriteLine(stud); }

            foreach (var sch in losered) {Console.WriteLine(sch.Name); } 
        }
    }  
}

