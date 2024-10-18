namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        private DateTime startTid { get; set; }
        private DateTime slutTid { get; set; }
        private int kostnad { get; set; }
        private Fordon hyrtFordon { get; set; }

        public Hyrning(Fordon hyrtFordon)
        {
            this.startTid = DateTime.Now;
            this.hyrtFordon = hyrtFordon;
            this.kostnad = 0; // Initieras till 0, uppdateras vid avslut
        }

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
        public void AvslutaHyra() // Ändrade parametern "Användare användare"
        {
            this.slutTid = DateTime.Now;
            BeräknaKostnad();
            UppdateraFordonStatus();
        }
        private void BeräknaKostnad()
        {
            var hyrestid = (slutTid - startTid).TotalSeconds; // Använd TotalSeconds istället för TotalMinutes
            kostnad = (int)hyrestid * 10; // Exempel: 1 kr per sekund
        }

        private void UppdateraFordonStatus()
        {
            hyrtFordon.Status = "Tillgänglig"; // Uppdatera fordonets status efter avslutad hyra
        }
    }
}
