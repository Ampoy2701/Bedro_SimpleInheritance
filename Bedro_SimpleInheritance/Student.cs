using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bedro_SimpleInheritance
{
    public class Student
    {
        // Properties of the student class
        public string Name { get; set; }
        public string Program { get; set; }

        // Call method for student class
        public void BasicInfo()
        {
            Console.WriteLine("\t---STUDENT DETAILS---\t\n");
            Console.WriteLine($"Name: {Name} \nProgram: {Program}\n");
        }
    }

    public class RegularStudent : Student // Derived Class
    {
        // Properties of the regularstudent class
        public string Section { get; set; }

        // Call method for regularstudent class 
        public void SectionEnrolled()
        {
            Console.WriteLine($"Section: {Section}\n");
        }
    }

    public class IrregularStudent : Student // Derived Class
    {
        // Properties of the irregularstudent class
        public string UnitsEnrolled { get; set; }

        // Call method for irregularstudent class
        public void EnrolledSemUnits()
        {
            Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
        }
    }
}
