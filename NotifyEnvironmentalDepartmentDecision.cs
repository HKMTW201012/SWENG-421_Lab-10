using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace HazardControlSystem
{
    public class NotifyEnvironmentalDepartmentDecision : IDecision
    {
        public string Description
        {
            get { return "Notify the municipal environment department and evacuate the company."; }
        }

        public void DoIt()
        {
            Console.WriteLine("The municipal environment department is notified.");
        }
    }
}