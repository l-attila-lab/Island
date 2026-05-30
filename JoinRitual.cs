using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Island_5
{
    public class JoinRitual
    {
        protected JoinRitual() { }

        public virtual void Perform(Shipwrecked s, List<Person> members) { }
    }

    public sealed class BloodPact : JoinRitual
    {

        private static readonly BloodPact instance = new BloodPact();
        private BloodPact() : base() { }

        public static BloodPact Instance
        {
            get { return instance; }
        }

        public override void Perform(Shipwrecked s, List<Person> members)
        {
            foreach (var m in members)
            {
                m.ReduceStrength(1);
            }
            s.ReduceStrength(1);
        }

    }

    public sealed class HuntBeast : JoinRitual
    {
        public static readonly HuntBeast instance = new HuntBeast();
        private HuntBeast() : base() { }

        public static HuntBeast Instance
        {
            get { return instance; }
        }

        public override void Perform(Shipwrecked s, List<Person> members)
        {
            s.ReduceStrength(5);
        }

    }
}
