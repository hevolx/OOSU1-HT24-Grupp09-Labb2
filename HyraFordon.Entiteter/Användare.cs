namespace HyraFordon.Entiteter
{
    public class Användare
    {
        public Person person { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        private string accessNivå { get; set; }
        public List<Hyrning> hyresHistorik { get; set; }
        public Användare(string mejlAdress, string lösenOrd, string accessNivå)
        {
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            this.accessNivå = accessNivå;
            this.hyresHistorik = new List<Hyrning>();
        }
        //public Person Person
        //{
        //    get { return person; }
        //    set { person = value; }
        //}
        //public string förNamn
        //{
        //    get { return person.förNamn; }
        //    set { Person.FörNamn = value; }
        //}
        //public string efterNamn
        //{
        //    get { return Person.EfterNamn; }
        //}
        public string MejlAdress
        {
            get { return mejlAdress; }
            set { mejlAdress = value; }
        }
        public string AccessNivå
        {
            get { return accessNivå; }
            set { accessNivå = value; }
        }
        public List<Hyrning> HyresHistorik
        {
            get { return hyresHistorik; }
            set { hyresHistorik = value; }
        }
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }
        public void LäggTillHyresHistorik(Hyrning hyrning)
        {
            HyresHistorik.Add(hyrning); // Lägg till hyrningen i listan
        }

    }
}
