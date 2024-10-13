namespace HyraFordon.Presentationslager
{
    public class Program
    {
        static StartMeny startMeny = new StartMeny();
        private static MenyKontext kontext = null;
        //private static SkapaKontoMeny skapaKonto = null;
        static void Main(string[] args)
        {
            kontext = new MenyKontext();
            startMeny.VisaMeny(kontext);
        }
    }
}
