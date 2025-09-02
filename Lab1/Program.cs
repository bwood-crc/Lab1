using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxLibrary;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double my_amount = 9.99;

            double price = Tax.CalculateTax(my_amount) + my_amount;

            Console.WriteLine($"The final price is : {price:c}");

        }
    }
}
