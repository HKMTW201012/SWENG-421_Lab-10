using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public class CEO : Employee
    {
        public CEO(string name)
            : base(name, Rank.CEO)
        {

        }

        public override void SeeDanger(Employee reporter)
        {
            Console.WriteLine(Name + " received a danger report from " + reporter.Name + ".");
            CallMeeting();

            List<IDecision> decisions = new List<IDecision>();

            foreach (Employee subordinate in Subordinates)
            {
                Manager manager = subordinate as Manager;
                if (manager != null)
                {
                    decisions.Add(manager.SuggestedDecision());
                }
            }

            IDecision finalDecision = Grant(decisions);

            Console.WriteLine(Name + " grants the decision: " + finalDecision.Description);
            finalDecision.DoIt();

            Console.WriteLine("A company-range evacuation order is issued.");
            EvacuateCascade();
        }

        public void CallMeeting()
        {
            Console.WriteLine(Name + " calls all managers to meeting.");
        }

        public IDecision Grant(List<IDecision> decisions)
        {
            if (decisions == null || decisions.Count == 0)
            {
                throw new InvalidOperationException("No decisions generated.");
            }

            //The final decision must be reported to the environmental department.
            return decisions[0];
        }
    }
}