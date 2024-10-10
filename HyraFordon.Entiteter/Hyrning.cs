using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        private int tid { get; set; }
        private int kostnad { get; set; }

        public Hyrning(int tid, int kostnad)
        {
            this.tid = tid;
            this.kostnad = kostnad;
        }
    }
}
