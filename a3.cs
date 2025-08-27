using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class a3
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

       
        public a3()
        {
            rollNo = 0;
            name = "Unknown";
            course = "Not Assigned";
        }

        
        public a3(int roll, string name, string course)
        {
            this.rollNo = roll;
            this.name = name;
            this.course = course;
        }

      
        public void Display()
        {
            Console.WriteLine("Student Details:");
            Console.WriteLine($"Roll No: {rollNo}");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Course: {course}");
        }
    }

 
    class TestStudent
    {
        static void Main(string[] args)
        {
          
            a3 student1 = new a3();
            student1.Display();

            Console.WriteLine(); 

            
            a3 student2 = new a3(101, "vandan", "Computer Science");
            student2.Display();

            Console.WriteLine();

          
            student2.Name = "catena";
            student2.Course = "Software Engineering";
            Console.WriteLine("After update:");
            student2.Display();
        }
    }
}
