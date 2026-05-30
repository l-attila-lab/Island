using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Island_5
{
    public class Person
    {

        protected string Name;
        public int Strength { get; protected set; }
        public int Age { get; protected set; }
        public House? Home { get; protected set; }
        protected Island Island { get; set; }

        public Person(string name, int strength, int age)
        {
            if (strength <= 0 || age <= 0) throw new ArgumentException("Invalid argument(s) for Shipwrecked constructor.");

            Name = name;
            Strength = strength;
            Age = age;
            Home = null;
        }

        public void ReduceStrength(int n)
        {
            Strength = Math.Max(0, Strength - n);

            if (Strength == 0)
            {
                Die();
            }

        }

        public virtual void Die()
        {
            Strength = 0;
            if (Home != null) Leave();
        }

        public void Leave()
        {
            if (Home == null) throw new Exception("Cannot leave a house you dont inhabit.");
            Home.Residents.Remove(this);
            Home = null;
        }

        public void WorkOnHouse(House h)
        {
            Home = h;
            ReduceStrength(3);
        }

    }
}
