using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class WhileLoop
    {

class WhileLoops
    {
        static void Main()
        {
            int i = 1;

            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue; // skip multiples of 4
                }

                if (i == 15)
                {
                    break; // stop when number is 15
                }

                Console.WriteLine(i);
                i++;
            }
        }
    }

}
}
