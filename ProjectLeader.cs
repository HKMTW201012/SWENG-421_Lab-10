using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public class ProjectLeader : Employee
    {
        public ProjectLeader(string name)
            : base(name, Rank.ProjectLeader)
        {

        }

        public override void SeeDanger(Employee reporter)
        {
            Console.WriteLine(Name + " received a danger report from " + reporter.Name + ".");

            foreach (Employee subordinate in Subordinates)
            {
                subordinate.FixIt();
            }

            if (Head != null)
            {
                Head.SeeDanger(this);
            }
        }
    }
}
