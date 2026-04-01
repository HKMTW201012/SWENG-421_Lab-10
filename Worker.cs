using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public class Worker : Employee
    {
        public Worker(string name)
            : base(name, Rank.Worker)
        {
        }

        public override void SeeDanger()
        {
            Console.WriteLine(Name + " detects a gas leak.");
            base.SeeDanger();
        }
    }
}