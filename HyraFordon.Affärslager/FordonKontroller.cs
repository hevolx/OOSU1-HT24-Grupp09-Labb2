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
        public List<string> HämtaFordonTyp()
        {
            return new List<string> { "Elspark", "Elscooter" };
        }
        public List<string> HämtaFordonStatus()
        {
            return new List<string> { "Tillgänglig", "Laddning", "Trasig" };
        }
        public void TaBortFordon(int fordonID)
        {
            fordonRepository.TaBortFordon(fordonID);
        }
        public void LäggTillFordon(Fordon nyttFordon)
        {
            fordonRepository.LäggTillFordon(nyttFordon);
        }
        public void UppdateraAntalFordonVidStation()
        {
            fordonRepository.UppdateraAntalFordonVidStation();
        }
    }
}
