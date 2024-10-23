using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public class MenyKontext
    {
        public Session session { get; set; }
        public AnvändareKontroller användareKontroller { get; private set; }
        public FordonKontroller fordonKontroller { get; private set; }
        public PersonKontroller personKontroller { get; private set; }
        public StationKontroller stationKontroller { get; private set; }

        public MenyKontext()
        {
            användareKontroller = new AnvändareKontroller();
            fordonKontroller = new FordonKontroller();
            personKontroller = new PersonKontroller();
            stationKontroller = new StationKontroller();
        }
    }
}
