namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        public Fordon Fordon { get; set; }
        public Användare Användare { get; set; }
        public DateTime StartTid { get; set; }
        public DateTime SlutTid { get; set; }
        public decimal Kostnad { get; set; }
        public Station StartStation { get; set; }
        public Station SlutStation { get; set; }

        public Hyrning(Fordon fordon, Användare användare, Station startStation)
        {
            Fordon = fordon;
            Användare = användare;
            StartStation = startStation;
            StartTid = DateTime.Now;
        }

        public void AvslutaHyra(Station slutStation)
        {
            SlutTid = DateTime.Now;
            SlutStation = slutStation;
            Kostnad = BeräknaKostnad();
        }

        private decimal BeräknaKostnad()
        {
            var tidsskillnad = SlutTid - StartTid;
            return (decimal)tidsskillnad.TotalHours * 100;  // Exempel: 100 kr per timme
        }
    }
}
