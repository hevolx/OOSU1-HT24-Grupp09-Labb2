namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        public DateTime StartTid { get; private set; }
        public DateTime SlutTid { get; private set; }
        public int Kostnad { get; private set; }
        public Fordon HyrtFordon { get; private set; }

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
