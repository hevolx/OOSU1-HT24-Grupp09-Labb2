using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class FordonKontroller
    {
        // Egenskap
        private FordonRepository fordonRepository = null;
        
        // Konstruktor
        public FordonKontroller()
        {
            fordonRepository = new FordonRepository();
        }
        public List<Fordon> HämtaFordon()
        {
            return fordonRepository.HämtaFordon();
        }
        
        #region "Hämta fordonets typ & status"
        /// <summary>
        /// Hämtar en lista över fordonstyper.
        /// </summary>
        /// <returns>En lista av strängar som representerar typer av fordon</returns>
        public List<string> HämtaFordonTyp()
        {
            return new List<string> { "Elspark", "Elscooter" };
        }
        public List<string> HämtaFordonStatus()
        {
            return new List<string> { "Tillgänglig", "Laddning", "Trasig" };
        }
        #endregion
        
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
