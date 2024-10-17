using HyraFordon.Datalager;
using HyraFordon.Entiteter;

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
    }
}
