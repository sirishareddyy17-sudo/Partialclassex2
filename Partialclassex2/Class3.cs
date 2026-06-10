using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partialclassex2
{
    partial class Hospital
    {
        int did;
        string dname;
        string dspecialized;
        public Hospital(string dname,string dspecialized)
        {
           
            this.dname = dname;
            this.dspecialized = dspecialized;
        }
        internal void Doctordetails()
        {
           
            Console.WriteLine("Doctor name is:" + dname);
            Console.WriteLine("doctor specialized in:" + dspecialized);
        }
    }
    internal class Class3
    {
    }
}
