using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task_5
{
    internal class Array
    {

class ForeachArray
    {
        static void Main()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }

            Console.WriteLine("Sum of all elements = " + sum);
        }
    }

}
}
