using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public interface IDecision
    {
        string Description { get; }
        void DoIt();
    }
}
