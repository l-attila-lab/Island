using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Island_5
{
    public class Clan
    {
        public string Name { get; private set; }
        public List<Person> Members { get; private set; }
        public Island island { get; private set; }
        public JoinRitual joinRitual { get; private set; }
        public House House { get; set; }

        public Clan(string n, List<string> ns, List<int> ss, List<int> as_, Island i, JoinRitual j)
        {
            Members = new();

            for (int k=0; k<ns.Count; k++)
            {
                Members.Add(new Inhabitant(ns[k], ss[k], as_[k], this, i));
            }

            Name = n;
            island = i;
            joinRitual = j;

        }

        public void OldestPersonDies()
        {
            Person member = Members[0];
            int maxAge = member.Age;

            foreach (Person p in Members)
            {
                if (p.Age > maxAge)
                {
                    member = p;
                    maxAge = p.Age;
                }
            }

            member.Die();

        }

        public void MemberDied(Person member)
        {
            Members.Remove(member);
            if (Members.Count == 0)
            {
                island.Clans.Remove(this);
            }
        }

        public void Join(Shipwrecked s)
        {
            if (s.Clan != null)
            {
                throw new Exception("Shipwrecked is already in a clan.");
            }

            joinRitual.Perform(s, Members);

            if (s.Strength > 0)
            {
                Members.Add(s);
                s.Clan = this;
            }
        }

    }
}
