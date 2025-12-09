using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How old are you");
            string ageInput = Console.ReadLine();
            try
            {
                int age = Int32.Parse(ageInput);
                int birthYear = 2025 - age;
                Console.WriteLine("Oh, " + ageInput +
                    " So your brith year is " + birthYear);

                if (birthYear <= 1980)
                {
                    Console.WriteLine("Gen x ");
                }
                else if (birthYear >= 1981 && birthYear <= 1996)
                {
                    Console.WriteLine("Gen Y ");
                }
                else if (birthYear >= 1997 && birthYear <= 2012)
                {
                    Console.WriteLine("Gen Z ");
                }
                else if (birthYear >= 2013)
                {
                    Console.WriteLine("Gen Alpha ");
                }




            }
            catch (Exception ex)
            {
                Console.WriteLine("You input wrong number.");
            }
        }
    }
}
