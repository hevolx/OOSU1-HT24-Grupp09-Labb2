namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        public DateTime StartTid { get; set; }
        public DateTime SlutTid { get; set; }
        public int Kostnad { get; set; }
        public Fordon HyrtFordon { get; set; }

        public Hyrning(Fordon hyrtFordon)
        {
            StartTid = DateTime.Now;
            HyrtFordon = hyrtFordon;
            Kostnad = 0; // Initieras till 0, uppdateras vid avslut
        }
        public void AvslutaHyra(Användare inloggadAnvändare)//??
        {
            SlutTid = DateTime.Now;
            BeräknaKostnad();
            UppdateraFordonStatus();
        }
        private void BeräknaKostnad()
        {
            var hyrestid = (SlutTid - StartTid).TotalSeconds; // Använd TotalSeconds istället för TotalMinutes
            Kostnad = (int)hyrestid * 100; // Exempel: 1 kr per sekund
        }

        private void UppdateraFordonStatus()
        {
            HyrtFordon.status = "Tillgänglig"; // Uppdatera fordonets status efter avslutad hyra
        }
    }
}
