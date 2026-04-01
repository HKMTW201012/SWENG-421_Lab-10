using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public class Manager : Employee
    {
        public Manager(string name)
            : base(name, Rank.Manager)
        {
        }

        public override void SeeDanger(Employee reporter)
        {
            Console.WriteLine(Name + " received a danger report from " + reporter.Name + ".");

            string info = reporter.ProvideInfo();
            Console.WriteLine(info);

            ContactBoss();

            if (Head != null)
            {
                Head.SeeDanger(this);
            }
        }

        public override void ContactBoss()
        {
            Console.WriteLine(Name + " is contacting the CEO.");
        }

        public override IDecision SuggestedDecision()
        {
            Console.WriteLine(Name + " suggests a decision.");
            return new NotifyEnvironmentalDepartmentDecision();
        }
    }
}