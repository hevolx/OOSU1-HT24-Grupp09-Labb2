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
        #region "Full properties"       
        public string MejlAdress
        {
            get { return mejlAdress; }
            set { mejlAdress = value; }
        }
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
        /// <summary>
        /// Verifierar om det angivna lösenordet matchar det lagrade lösenordet.
        /// </summary>
        /// <param name="inmatatLösenord">Det lösenord som ska verifieras mot det lagrade lösenordet.</param>
        /// <returns>Returerar true om lösenorden matchar, annars false.</returns>
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }

        /// <summary>
        /// Lägger till en ny hyrning i hyreshistoriken.
        /// </summary>
        /// <param name="hyrning">Instansen av hyresobjektet som ska läggas till i historiken.</param>
        public void LäggTillHyresHistorik(Hyrning hyrning)
        {
            HyresHistorik.Add(hyrning);
        }
        #endregion
    }
}
