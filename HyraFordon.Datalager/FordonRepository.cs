using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Datalager
{
    public class FordonRepository
    {
        private Databas databas;

        public FordonRepository()
        {
            databas = Databas.Instans;
        }

        public List<Fordon> HämtaFordon()
        {
            return databas.HämtaFordon();
        }
        public void TaBortFordon(int fordonId)
        {
            databas.TaBortFordon(fordonId);
        }
        public void LäggTillFordon(Fordon nyttFordon)
        {
            databas.LäggTillFordon(nyttFordon);
        }
    }
}
