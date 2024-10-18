using HyraFordon.Entiteter;

namespace HyraFordon.Datalager
{
    public class AnvändareRepository
    {
        private Databas databas;
        public AnvändareRepository()
        {
            databas = Databas.Instans;
        }

        #region "Användare"
        //public List<Användare> HämtaAnvändare()
        //{
        //    return databas.HämtaAnvändare();
        //}
        
        public Användare HämtaAnvändaren(string mejlAdress)
        {
            return databas.HämtaAnvändare(mejlAdress);
        }
        #endregion
    }
}
    