namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        // Egenskaper
        private DateTime startTid { get; set; }
        private DateTime slutTid { get; set; }
        private int kostnad { get; set; }
        private Fordon hyrtFordon { get; set; }

        // Konstruktor
        public Hyrning(Fordon hyrtFordon)
        {
            this.hyrtFordon = hyrtFordon;
            startTid = DateTime.Now;
            kostnad = 0; // Initieras till 0, uppdateras vid avslut
        }

        #region "Property"
        public DateTime StartTid
        {
            get { return startTid; }
        }
        public DateTime SlutTid
        {
            get { return slutTid; }
        }
        public int Kostnad
        {
            get { return kostnad; }
        }
        public Fordon HyrtFordon
        {
            get { return hyrtFordon; }
        }
        #endregion

        #region "Metoder"
        public void AvslutaHyra() // Ändrade parametern "Användare användare"
        {
            slutTid = DateTime.Now;
            BeräknaKostnad();
            UppdateraFordonStatus();
        }
        private void BeräknaKostnad()
        {
            double hyrestid = (slutTid - startTid).TotalSeconds; // Använd TotalSeconds istället för TotalMinutes
            kostnad = (int)hyrestid * 10; // Exempel: 1 kr per sekund
        }
        private void UppdateraFordonStatus()
        {
            hyrtFordon.Status = "Tillgänglig"; // Uppdatera fordonets status efter avslutad hyra
        }
        #endregion
    }
}
