using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class Program
    {
        static Func<int,int> Square = x => x * x;
        static void Main(string[] args)
        {
            int Result = Square(5);
            Console.WriteLine($"The square of 5 : {Result}");
            Console.ReadKey();
        }
    }

