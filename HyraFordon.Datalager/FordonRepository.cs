using HyraFordon.Entiteter;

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
    }
}
