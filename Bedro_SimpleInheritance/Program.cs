using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bedro_SimpleInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Name: John Paul T. Bedro    Section IT306
            // Exercise Title : Simple Inheritance

            // Instantiate student class
            Student student1 = new Student
            {
                Name = "Ama",
                Program = "Information Technology"
            };
            //Call student method
            student1.BasicInfo();

            // Instantiate regularstudent class
            RegularStudent regularStudent2 = new RegularStudent
            {
                Name = "April",
                Program = "Information Technology",
                Section = "IT306"
            };
            //Call student method
            regularStudent2.BasicInfo();
            regularStudent2.SectionEnrolled();

            // Instantiate irregularstudent class
            IrregularStudent irregularStudent3 = new IrregularStudent
            {
                Name = "Paul",
                Program = "Criminology",
                UnitsEnrolled = "14 units"
            };
            //Call student method
            irregularStudent3.BasicInfo();
            irregularStudent3.EnrolledSemUnits();

            Console.ReadKey();
        }
    }
}
