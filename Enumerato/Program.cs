using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enumerato
{
    /*
     * Enum:
     * Enum is a value type.
     * To define enum we have to use a keyword called  "ENUM"
     * using enum we can create our own user defiend types.
     * enum is a collection of string constants which 
     * represents integer constants/
     * 
     */
    enum weekdays
    {
        Monday=1,
        Tuesday=2,
        Wednesday=3,
        Thursday=4,
        Friday=5,
        Saturday=6,
        Sunday=7
    }
    class myclass
    {
        internal static void Display(weekdays d)
        {
            switch(d)
            {
                case weekdays.Monday:
                    Console.WriteLine("Today is first day of the week");
                    break;
                    case weekdays.Tuesday:
                    Console.WriteLine("Today is second day of the week");
                    break;
                    case weekdays.Wednesday:
                    Console.WriteLine("Today is thrid day of the week");
                    break;
                    case weekdays.Thursday:
                    Console.WriteLine("Today is fourth day of the week");
                    break;
                    case weekdays.Friday:
                    Console.WriteLine("Today is fifth day of the week");
                    break;
                    case weekdays.Saturday:
                    Console.WriteLine("Today is sixth day of the week");
                    break;
                    case weekdays.Sunday:
                    Console.WriteLine("Today is seventh day of the week");
                    break;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            weekdays day=weekdays.Monday;
            myclass.Display(day);

        }
    }
}
