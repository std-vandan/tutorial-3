using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tutorial_3
{
    internal class a6
    {
        private double length;   

        public a6()
        {
  
            length = 10;

          
            Console.WriteLine("Object is being created, length = " + length);
        }

        public void setLength(double len)
        {
              
            length = len;
        }

        public double getLength()
        {
             
            return length;
        }
    }

    class TestLine
    {
        static void Main(string[] args)
        {
            a6 line = new a6();    

           
            Console.WriteLine("Length of line : {0}", line.getLength());

           
            line.setLength(6);

            Console.WriteLine("Length of line : {0}", line.getLength());

            Console.ReadKey();
        }
    }
}


