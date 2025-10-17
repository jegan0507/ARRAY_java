using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] sales = new int[3];
            string[] month = { "jan", "feb", "mar" };
            for(int i=0;i<month.Length;i++)
            {
                Console.Write($"Enter sales of {month[i]}:");
                sales[i] = int.Parse(Console.ReadLine());
            }
            int tot = 0;
            for(int i=0;i<month.Length;i++)
            {
                Console.WriteLine($"{month[i]}\t{sales[i]}");
                tot +=  sales[i];
            }
            Console.WriteLine($"Total is:{tot}");
            Console.ReadLine();
        }
    }
}
