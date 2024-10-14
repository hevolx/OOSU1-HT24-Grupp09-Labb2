namespace HyraFordon.Entiteter
{
    public class Konto // Implementera arv från Användare?
    {
        private string betalningsMetod { get; set; }
        private List<Hyrning> hyrningHistorik { get; set; } // TODO : Implementera mer användbar kod i Hyrning klassen.
        public Konto(string betalningsMetod, List<Hyrning> hyrningHistorik)
        {
            this.hyrningHistorik = hyrningHistorik;
            this.betalningsMetod = betalningsMetod;
        }
    }
}
