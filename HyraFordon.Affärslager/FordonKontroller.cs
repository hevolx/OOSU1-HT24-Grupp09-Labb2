using HyraFordon.Datalager;
using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Affärslager
{
    public class FordonKontroller
    {
        private FordonRepository fordonRepository = null;

        public FordonKontroller()
        {
            fordonRepository = new FordonRepository();
        }
        public List<Fordon> HämtaFordon()
        {
            return fordonRepository.HämtaFordon();
        }
        public void TaBortFordon(int fordonId)
        {
            fordonRepository.TaBortFordon(fordonId);
        }
        public void LäggTillFordon(Fordon nyttFordon)
        {
            fordonRepository.LäggTillFordon(nyttFordon);
        }
    }
}
