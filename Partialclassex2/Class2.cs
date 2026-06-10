using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partialclassex2
{
    partial class Hospital
    {
        int pid;
        string pname;
        string ptype;

        public Hospital(int pid, string pname, string ptype)
        {
            this.pid = pid;
            this.pname = pname;
            this.ptype = ptype;

        }
        internal void PatientDetails()

        {
            Console.WriteLine("patient id is:" + pid);
            Console.WriteLine("patinet name is:" + pname);
            Console.WriteLine("patient type:" + ptype);

        }
        internal class Class2
        {
        }
    }
}
