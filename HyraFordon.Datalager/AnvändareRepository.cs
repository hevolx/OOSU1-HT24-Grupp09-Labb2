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
        public List<Användare> HämtaAnvändare()
        {
            return databas.HämtaAnvändare();
        }
        //public Användare HämtaAnvändaren(int användarID)
        //{
        //    return databas.HämtaAnvändare(användarID);
        //}
        public Användare HämtaAnvändaren(string mejlAdress)
        {
            return databas.HämtaAnvändaren(mejlAdress);
        }
        //public Användare SkapaAnvändaren(Person person, string mejlAdress, string lösenOrd)
        //{
        //    return databas.SkapaAnvändare(person, mejlAdress, lösenOrd);
        //}
        #endregion
    }
}
