using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partialclassex2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hospital h = new Hospital("Apollo", "santhoshnagar",322);
            h.Display();
            h = new Hospital(1, "Sunitha", "inpatient");
            h.PatientDetails();
            h = new Hospital("surekha", "ENT");
            h.Doctordetails();
            h = new Hospital(1122, 25000);
            h.Bill();
        }
    }
}
