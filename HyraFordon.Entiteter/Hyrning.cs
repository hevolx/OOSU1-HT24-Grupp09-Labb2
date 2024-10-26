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

        #region "Properties"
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
        /// <summary>
        /// Avslutar hyresperioden genom att sätta sluttid, beräkna kostnaden,
        /// och uppdatera statusen för det hyrda fordonet.
        /// </summary>
        public void AvslutaHyra()
        {
            slutTid = DateTime.Now;
            BeräknaKostnad();
            UppdateraFordonStatus();
        }

        /// <summary>
        /// Beräknar kostnaden för hyran baserat på hyrestiden.
        /// Kostnaden beräknas som antalet sekunder multiplicerat med 10.
        /// </summary>
        private void BeräknaKostnad()
        {
            double hyrestid = (slutTid - startTid).TotalSeconds;
            kostnad = Convert.ToInt32(hyrestid);
            kostnad *= 10;
        }

        /// <summary>
        /// Uppdaterar statusen för det hyrda fordonet till "Tillgänglig".
        /// </summary>
        private void UppdateraFordonStatus()
        {
            hyrtFordon.Status = "Tillgänglig";
        }
        #endregion
    }
}
