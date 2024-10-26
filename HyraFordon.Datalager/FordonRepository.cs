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
        
        /// <summary>
        /// Hämtar en lista över alla fordon från databasen.
        /// </summary>
        /// <returns>En lista med alla fordon i databasen.</returns>
        public List<Fordon> HämtaFordon()
        {
            return databas.HämtaFordon();
        }
        
        /// <summary>
        /// Tar bort ett fordon från databasen baserat på fordonets ID.
        /// </summary>
        /// <param name="fordonID">ID för fordonet som ska tas bort.</param>
        public void TaBortFordon(int fordonID)
        {
            databas.TaBortFordon(fordonID);
        }
        
        /// <summary>
        /// Lägger till ett nytt fordon i databasen.
        /// </summary>
        /// <param name="nyttFordon">Det nya fordonet som ska läggas till i databasen.</param>
        public void LäggTillFordon(Fordon nyttFordon)
        {
            databas.LäggTillFordon(nyttFordon);
        }

        /// <summary>
        /// Uppdaterar antalet fordon vid varje station baserat på aktuell status och tillgänglighet.
        /// </summary>
        public void UppdateraAntalFordonVidStation()
        {
            databas.UppdateraAntalFordonVidStation();
        }
    }
}
