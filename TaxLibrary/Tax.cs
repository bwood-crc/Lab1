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

        /// <summary>
        /// Calculates the tax for the amount provided.  Does NOT add the tax to the input amount.
        /// </summary>
        /// <param name="amt">The amount to calculate tax from.</param>
        /// <returns>The tax amount alone.</returns>
        public static double CalculateTax(double amt)
        {
            return amt * (TAX_PCT / 100);
        }

        public static double AddTax(double amt)
        {
            return amt + CalculateTax(amt);
        }

        public static double CalculateTax(double[] amts)
        {
            // Sum the amounts and calculate tax on the total
            double total = amts.Sum();
            return CalculateTax(total);
        }

        public static double AddTax(double[] amts)
        {
            // Sum the amounts and add tax to the total
            double total = amts.Sum();
            return AddTax(total);
        }
    }
}
