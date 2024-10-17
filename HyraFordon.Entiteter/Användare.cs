namespace HyraFordon.Entiteter
{
    public class Användare
    {
        //private Person person {get; set; }
        public Person person { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        private string accessNivå { get; set; }
        public List<Hyrning> HyresHistorik { get; private set; }
        public Användare(string mejlAdress, string lösenOrd, string accessNivå)
        {
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            this.accessNivå = accessNivå;
            HyresHistorik = new List<Hyrning>();
        }
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }
        public string MejlAdress
        {
            get { return mejlAdress; }
            set {  mejlAdress = value; }
        }
        public string AccessNivå
        {
            get { return accessNivå; }
            set { accessNivå = value; }
        }
        public string förNamn
        {
            get { return person.FörNamn; }
        }
        public string efterNamn
        {
            get { return person.EfterNamn; }
        }
        public void LäggTillHyresHistorik(Hyrning hyrning)
        {
            HyresHistorik.Add(hyrning); // Lägg till hyrningen i listan
        }

    }
}
