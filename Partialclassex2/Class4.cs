using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partialclassex2
{
    partial class Hospital
    {
        int bid;
        double amount;

        public Hospital(int bid, double amount)
        {
            this.bid = bid;
            this.amount = amount;
        }
        public void Bill()
        {
            Console.WriteLine("Bill id is:" + bid);
            Console.WriteLine("Bill paid is:" + amount);
        }
        internal class Class4
        {
        }
    }
}