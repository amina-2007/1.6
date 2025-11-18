using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static _1._6.Program;

namespace _1._6
{
    internal class Ministry
    { 
            public List<School> Schools { get; set; }

            public Ministry()
            {
                Schools = new List<School>();
            }

            public List<Student> FilterHonors()
            {
                List<Student> honors = new List<Student>();

                foreach (var school in Schools)
                {
                    var honor = school.Analyze(student => student.AverageGrade == 5.0);
                if (honor.Count> 0)
                    honors.AddRange(honor); 
                }

                return honors;
            }

            public List<School> FilterLoser()
            {
                var loserSchools = new List<School>();

                foreach (var school in Schools)
                {
                    var losers = school.Analyze(student => student.AverageGrade < 3.0);
                   if (losers.Count> 0)
                        loserSchools.Add(school);
                    
                }

                return loserSchools;
            }
        public void AddSchool(School school)
        {
            Schools.Add(school);
        }
    }
}
