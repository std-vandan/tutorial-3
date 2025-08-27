using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class a4
    {

        private int rollNo;
        private string name;
        private string course;


        public int RollNo
        {
            get { return rollNo; }
            set { rollNo = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Course
        {
            get { return course; }
            set { course = value; }
        }


        public a4(int roll, string name, string course)
        {
            this.rollNo = roll;
            this.name = name;
            this.course = course;
        }


        public void Display()
        {
            Console.WriteLine($"Roll No: {rollNo}, Name: {name}, Course: {course}");
        }
    }

    class a
    {
        static void Main(string[] args)
        {

            a4[] students = new a4[5];


            students[0] = new a4(101, "vandan", "Computer Science");
            students[1] = new a4(102, "mitlo", "Information Technology");
            students[2] = new a4(103, "yash", "Electronics");
            students[3] = new a4(104, "dhulo", "Mechanical");
            students[4] = new a4(105, "xyz", "Civil Engineering");

           
            Console.WriteLine("=== List of Students ===");
            foreach (a4 s in students)
            {
                s.Display();
            }
        }
    }
}
