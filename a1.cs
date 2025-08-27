using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class a1
    {
        
        private string name;
        private int age;
        private double percentage;

        
        public void SetData(string studentName, int studentAge, double studentPercentage)
        {
            name = studentName;           
            age = studentAge;             
            percentage = studentPercentage; 
        }

       
        public void DisplayData()
        {
            Console.WriteLine("Name: " + name);           
            Console.WriteLine("Age: " + age);             
            Console.WriteLine("Percentage: " + percentage); 
            Console.WriteLine("--------------------------");
        }
    }

   
    class Demo
    {
        public Demo()
        {
        }

        static void Main(string[] args)
        {
            
            a1 student1 = new a1();
            a1 student2 = new a1();

           
            student1.SetData("Ravi", 20, 85.5);
            student2.SetData("Sneha", 22, 91.2);

            Console.WriteLine("Student 1 Details:");
            student1.DisplayData();

            Console.WriteLine("Student 2 Details:");
            student2.DisplayData();
        }
    }
}
