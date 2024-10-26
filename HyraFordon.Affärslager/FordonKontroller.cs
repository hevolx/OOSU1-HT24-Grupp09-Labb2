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

        /// <summary>
        /// Hämtar en lista över alla fordon genom fordonrepository.
        /// </summary>
        /// <returns>En lista med alla fordon, hämtad från databasen.</returns>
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
    
        /// <summary>
        /// Hämtar en lista över fordon statusar.
        /// </summary>
        /// <returns>En lista av strängar som representerar statusen av fordon</returns>
        public List<string> HämtaFordonStatus()
        {
            return new List<string> { "Tillgänglig", "Laddning", "Trasig" };
        }
        #endregion

        /// <summary>
        /// Tar bort ett fordon från databasen genom att använda fordonets ID.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och repository.
        /// </summary>
        /// <param name="fordonID">ID för fordonet som ska tas bort.</param>
        public void TaBortFordon(int fordonID)
        {
            fordonRepository.TaBortFordon(fordonID);
        }

        /// <summary>
        /// Lägger till ett nytt fordon i databasen genom att använda en ny instans av Fordon.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och fordonRepository.
        /// </summary>
        /// <param name="nyttFordon">Det nya fordonet som ska läggas till.</param>
        public void LäggTillFordon(Fordon nyttFordon)
        {
            fordonRepository.LäggTillFordon(nyttFordon);
        }

        /// <summary>
        /// Uppdaterar antalet fordon vid varje station.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och fordonRepository.
        /// </summary>
        public void UppdateraAntalFordonVidStation()
        {
            fordonRepository.UppdateraAntalFordonVidStation();
        }
    }
}
