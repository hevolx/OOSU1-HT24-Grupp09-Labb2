using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        private int tid;
        private int kostnad;

        public Hyrning(int tid, int kostnad)
        {
            this.tid = tid;
            this.kostnad = kostnad;
        }
    }
}
