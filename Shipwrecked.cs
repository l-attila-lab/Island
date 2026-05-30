using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Island_5
{
    public class Shipwrecked : Person
    {

        public Clan? Clan { get; set; }

        public Shipwrecked(string name, int strength, int age) : base(name, strength, age)
        {
            Clan = null;
        }

        public void Arrive(Island i)
        {
            Island = i;
            ReduceStrength(5);
        }

        public override void Die()
        {
            base.Die();
            if (Clan != null)
            {
                Clan.MemberDied(this);
            }

            if (Island != null)
            {
                Island.Shipwreckeds.Remove(this);
            }

        }

    }
}
