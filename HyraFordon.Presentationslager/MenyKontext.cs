using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.Presentationslager
{
    /// <summary>
    /// Vi använder en menykontext för att användaren inte ska nå innehåller i databasen direkt,
    /// istället går det indirekt till en kontroller som använder en repository för att nå databasen.
    /// </summary>
    public class MenyKontext
    {
        public Session session { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public PersonKontroller personKontroller { get; set; }
        public KontoKontroller kontoKontroller { get; set; }
        public StationKontroller stationKontroller { get; set; }
        public FordonKontroller fordonKontroller { get; set; }

        public MenyKontext()
        {
            användareKontroller = new AnvändareKontroller();
            personKontroller = new PersonKontroller();
            kontoKontroller = new KontoKontroller();
            stationKontroller = new StationKontroller();
            fordonKontroller = new FordonKontroller();
        }
    }
}
