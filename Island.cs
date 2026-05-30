using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Island_5
{
    public abstract class Island
    {
        public List<Shipwrecked> Shipwreckeds { get; set; }
        protected List<House> Houses { get; set; }
        public List<Inhabitant> Inhabitants { get; protected set; }
        public List<Clan> Clans { get; protected set; }


        protected Island()
        {
            Shipwreckeds = new List<Shipwrecked>();
            Houses = new List<House>();
            Inhabitants = new List<Inhabitant>();
            Clans = new List<Clan>();
        }

        public void Arrive(Shipwrecked person)
        {
            if (Shipwreckeds.Contains(person))
            {
                throw new InvalidOperationException("Shipwrecked can not arrive twice on island.");
            }
            person.Arrive(this);

            Shipwreckeds.Add(person);
        }

        public void Build(List<Person> people)
        {
            foreach (var p in people)
            {
                if (!Shipwreckeds.Contains(p))
                {
                    throw new InvalidOperationException("Not arrived shipwrecked can not build house on island.");
                }
            }

            Houses.Add(new House(people));
        }

        public void Build(Clan clan)
        {
            if (clan.House != null) throw new InvalidOperationException("Clan can not build house if it already has one.");

            House h = new ClanHouse(clan);
            Houses.Add(h);

        }

        public virtual void Disaster()
        {
            foreach (var p in Shipwreckeds)
            {
                Effect(p);
            }

            foreach (var p in Inhabitants)
            {
                Effect(p);
            }

            foreach (var h in Houses)
            {
                Effect(h);
            }
        }

        public virtual void Effect(Shipwrecked person) { }

        public virtual void Effect(Inhabitant person) { }

        public virtual void Effect(House house) { }

        public (bool alive, int strength, Shipwrecked? person) WeakestShipwrecked()
        {
            bool alive = false;
            int minStrength = int.MaxValue;
            Shipwrecked? weakest = null;

            foreach (var p in Shipwreckeds)
            {
                if (p.Strength < minStrength)
                {
                    alive = true;
                    minStrength = p.Strength;
                    weakest = p;

                }
            }

            return (alive, minStrength, weakest);
        }

        public void NewClanAppears(string n, List<string> ns, List<int> ss, List<int> as_, JoinRitual j)
        {
            if (ns.Count == 0) throw new InvalidOperationException("Clan should have at least one member.");

            if (ns.Count != ss.Count || ns.Count != as_.Count) throw new InvalidOperationException("Clan should have same number of names, strengths and agilitys.");

            Clans.Add(new Clan(n, ns, ss, as_, this,j));
        }

        public List<string> ClansWithHouse()
        {
            List<string> clanswH = new();

            foreach (var c in Clans)
            {
                if (c.House != null && c.Members.Count > 0)
                {
                    clanswH.Add(c.Name);
                }
            }
            return clanswH;
        }


    }

    public class Tropical : Island
    {
        public Tropical() : base() { }

        public override void Effect(Shipwrecked person)
        {
            if (person.Home == null)
            {
                person.ReduceStrength(3);
            }
        }

        public override void Effect(Inhabitant person)
        {
            if (person.Home == null)
            {
                person.ReduceStrength(2);
            }
        }

        public override void Effect(House house)
        {
            house.ReduceCondition(1);
        }
    }

    public class Mediterranean : Island
    {
        public Mediterranean() : base() { }
        public override void Effect(House house)
        {
            house.ReduceCondition(2);
        }
    }

    public class Desert : Island
    {
        public Desert() : base() { }

        public override void Disaster()
        {
            (bool b, _, Shipwrecked? person) = WeakestShipwrecked();
            if (person == null) return;

            if (b)
            {
                person.Die();
            }

            foreach (var h in Houses)
            {
                Effect(h);
            }

            foreach (var clan in Clans)
            {
                clan.OldestPersonDies();
            }
        }

        public override void Effect(House house)
        {
            house.ReduceCondition(1);
        }


    }

}