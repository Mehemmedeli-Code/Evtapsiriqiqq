using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QalanTapsiriq.Models;

namespace Qalantapsiriq
{
    internal class Program
    {
        static void Main()
        {
            Product product = new Product("Samsung", "Galaxy", 3000, 2300, 700, 0);
            product.Printinfo();
            product.Sale(2);
            product.Printinfo();
            product.Refill(5);
            product.Printinfo();
            product.Sale(8);

        }
    }


}
