using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partialclassex2
{
    partial class Hospital
    {
        string hname;
        string hloc;
        int hid;

        public Hospital(string hname, string hloc,int hid)
        {
            this.hname = hname;
            this.hloc = hloc;
            this.hid = hid;
        }
        internal void Display()
        {
            Console.WriteLine("Hospital name:" + hname);
            Console.WriteLine("Hospital location  is:" + hloc);
            Console.WriteLine("Hospital id is:" + hid);

        }
    }
    internal class Class1
    {
    }
}
