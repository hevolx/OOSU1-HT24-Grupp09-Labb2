namespace HyraFordon.Entiteter
{
    public class Hyrning
    {
        private int tid { get; set; }
        private int kostnad { get; set; }

        public Hyrning(int tid, int kostnad)
        {
            this.tid = tid;
            this.kostnad = kostnad;
        }
        public void hyrningHistorik() // Test metod, ej användbar
        {
            Console.WriteLine($"Din totala tid: {tid} och kostnad: {kostnad}");
        }
    }
}
