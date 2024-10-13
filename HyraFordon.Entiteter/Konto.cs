namespace HyraFordon.Entiteter
{
    public class Konto : Användare
    {
        private string betalningsMetod { get; set; }
        private List<Hyrning> hyrningHistorik { get; set; } // TODO : Implementera mer användbar kod i Hyrning klassen.
        public Konto(string betalningsMetod, List<Hyrning> hyrningHistorik, int användarID, Person person, string mejlAdress, string lösenOrd)
            : base(användarID, person, mejlAdress, lösenOrd)
        {
            this.hyrningHistorik = hyrningHistorik;
            this.betalningsMetod = betalningsMetod;
        }
    }
}
