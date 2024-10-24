namespace HyraFordon.Entiteter
{
    public class Användare
    {
        // Egenskaper
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        private string accessNivå { get; set; }
        private List<Hyrning> hyresHistorik { get; set; }
        
        // Konstruktor
        public Användare(string mejlAdress, string lösenOrd, string förNamn, string efterNamn, string accessNivå)
        {
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
            this.accessNivå = accessNivå;
            hyresHistorik = new List<Hyrning>();
        }
        #region "Full property"       
        public string MejlAdress
        {
            get { return mejlAdress; }
            set { mejlAdress = value; }
        }
        //public string LösenOrd
        //{
        //    get { return lösenOrd; }
        //}
        public string FörNamn
        {
            get { return förNamn; }
            set { förNamn = value; }
        }
        public string EfterNamn
        {
            get { return efterNamn; }
            set { efterNamn = value; }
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
        #endregion

        #region "Metoder"
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }
        public void LäggTillHyresHistorik(Hyrning hyrning)
        {
            HyresHistorik.Add(hyrning); // Lägg till hyrningen i listan
        }
        #endregion
    }
}
