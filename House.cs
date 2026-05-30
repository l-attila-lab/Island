using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Island_5
{
    public class House
    {
        public int Condition { get; protected set; }
        public List<Person> Residents { get; set; }

        public House(List<Person> people)
        {
            Condition = 10;
            foreach (var p in people)
            {
                if (p.Strength == 0 || p.Home != null)
                {
                    throw new Exception("Invalid constructor argument(s).");
                }

            }

            Residents = new(people);

            foreach (var p in Residents)
            {
                p.WorkOnHouse(this);
            }
        }

        public void ReduceCondition(int n)
        {
            if (Condition == 0) return;

            Condition = Math.Max(0, Condition - n);

            if (Condition == 0)
            {
                Collapse();
            }
        }

        public virtual void Collapse()
        {
            Condition = 0;
            List<Person> rs = new(Residents);
            foreach (var r in rs)
            {
                r.Leave();
                r.ReduceStrength(10);
            }

        }


    }
}
