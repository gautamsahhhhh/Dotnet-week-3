using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task_5
{
    internal class Whileloop
    {

class WhileLoop
    {
        static void Main()
        {
            int i = 1;

            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }

                if (i == 15)
                {
                    break;
                }

                Console.WriteLine(i);
                i++;
            }
        }
    }

}
}
