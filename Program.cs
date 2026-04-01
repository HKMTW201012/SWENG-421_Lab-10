using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HazardControlSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CEO steve = new CEO("Steve");

            Manager bob = new Manager("Bob");
            Manager rachel = new Manager("Rachel");

            Supervisor jack = new Supervisor("Jack");
            Supervisor jeff = new Supervisor("Jeff");

            ProjectLeader chuck = new ProjectLeader("Chuck");
            ProjectLeader denise = new ProjectLeader("Denise");

            Worker john = new Worker("John");
            Worker mary = new Worker("Mary");
            Worker jane = new Worker("Jane");

            Worker rob = new Worker("Rob");
            Worker ed = new Worker("Ed");
            Worker rick = new Worker("Rick");

            Worker joe = new Worker("Joe");
            Worker sam = new Worker("Sam");
            Worker greg = new Worker("Greg");

            Worker amy = new Worker("Amy");
            Worker wil = new Worker("Wil");
            Worker adam = new Worker("Adam");

            //CEO -> Managers
            steve.AddSubordinate(bob);
            steve.AddSubordinate(rachel);

            //Bob -> Jack, Jeff
            bob.AddSubordinate(jack);
            bob.AddSubordinate(jeff);

            //Rachel -> Chuck, Denise
            rachel.AddSubordinate(chuck);
            rachel.AddSubordinate(denise);

            //Jack -> John, Mary, Jane
            jack.AddSubordinate(john);
            jack.AddSubordinate(mary);
            jack.AddSubordinate(jane);

            //Jeff -> Rob, Ed, Rick
            jeff.AddSubordinate(rob);
            jeff.AddSubordinate(ed);
            jeff.AddSubordinate(rick);

            //Chuck -> Joe, Sam, Greg
            chuck.AddSubordinate(joe);
            chuck.AddSubordinate(sam);
            chuck.AddSubordinate(greg);

            //Denise -> Amy, Wil, Adam
            denise.AddSubordinate(amy);
            denise.AddSubordinate(wil);
            denise.AddSubordinate(adam);

            //Simulate the scenario
            john.SeeDanger();
        }
    }
}
