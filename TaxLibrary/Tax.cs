using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxLibrary
{
    public class Tax
    {
        public const double TAX_PCT = 14.975;

        public static double CalculateTax(double amt)
        {
            return amt * (TAX_PCT / 100);
        }

        public static double CalculateTax(double[] amts)
        {
            return amts.Sum();
        }
    }
}
