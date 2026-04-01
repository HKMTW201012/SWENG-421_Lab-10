using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HazardControlSystem
{
    public abstract class Employee
    {
        public string Name { get; private set; }
        public Rank Rank { get; private set; }
        public Employee Head { get; private set; }
        public List<Employee> Subordinates { get; private set; }

        protected Employee(string name, Rank rank)
        {
            Name = name;
            Rank = rank;
            Head = null;
            Subordinates = new List<Employee>();
        }

        public void AssignHead(Employee head)
        {
            if (head == null)
            {
                throw new ArgumentNullException("head");
            }

            if ((int)head.Rank <= (int)this.Rank)
            {
                throw new InvalidOperationException(
                    "Leader of " + Name + " must have a higher rank.");
            }

            Head = head;
        }

        public void AddSubordinate(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException("employee");
            }

            Subordinates.Add(employee);
            employee.AssignHead(this);
        }

        public virtual void SeeDanger()
        {
            if (Head == null)
            {
                throw new InvalidOperationException(Name + " has no leader assigned.");
            }

            Head.SeeDanger(this);
        }

        public virtual void SeeDanger(Employee reporter)
        {
            if (Head != null)
            {
                Head.SeeDanger(this);
            }
        }

        public virtual void FixIt()
        {
            Console.WriteLine(Name + " is fixing it.");
        }

        public virtual string ProvideInfo()
        {
            return "Information from " + Name;
        }

        public virtual void ContactBoss()
        {
            //default: do nothing
        }

        public virtual IDecision SuggestedDecision()
        {
            return new NotifyEnvironmentalDepartmentDecision();
        }

        public virtual void Evacuate()
        {
            Console.WriteLine(Name + " has evacuated.");
        }

        //Post-order sequence:
        //workers first, then supervisors/project leaders, then managers, then CEO
        public virtual void EvacuateCascade()
        {
            foreach (Employee subordinate in Subordinates)
            {
                subordinate.EvacuateCascade();
            }

            Evacuate();
        }
    }
}
