using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class a7
    {

        private string enrolmentNo;
        private string name;

        public string EnrolmentNo
        {
            get { return enrolmentNo; }
            set { enrolmentNo = value; }
        }       
        public string Name
        {
            get { return name; }
            set { name = value; }
        }        
        public a7()
        {
            enrolmentNo = "Not Assigned";
            name = "Unknown";
        }       
        public a7(string enrolmentNo, string name)
        {
            this.enrolmentNo = enrolmentNo;
            this.name = name;
        }     
        public void Display()
        {
            Console.WriteLine("Enrolment No: " + EnrolmentNo);
            Console.WriteLine("Name: " + Name);
        }
    }

    class b
    {
        static void Main(string[] args)
        {
 
            a7 s1 = new a7();
            s1.EnrolmentNo = "RK001";
            s1.Name = "abc";
            s1.Display();
            Console.WriteLine();
            a7 s2 = new a7("RK002", "xyz");
            s2.Display();
            Console.ReadLine();
        }
    }
}

