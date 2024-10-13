using HyraFordon.Presentationslager.Meny_;

namespace HyraFordon.Presentationslager
{
    public class StartMeny : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            bool val = false;
            Console.WriteLine("1. Logga in");
            Console.WriteLine("2. Skapa konto");
            int giltigtVal = int.Parse(Console.ReadLine());

            while (!val)
            {
                switch (giltigtVal)
                {
                    case 1:
                        LoggaInMeny loggaInMeny = new LoggaInMeny();
                        loggaInMeny.VisaMeny(kontext);
                        val = true;
                        break;
                    case 2:
                        SkapaKontoMeny skapaKontoMeny = new SkapaKontoMeny();
                        skapaKontoMeny.VisaMeny(kontext);
                        // TODO : Skapa konto
                        val = true;
                        break;
                    default:
                        Console.WriteLine("Fel val");
                        break;

                }
            }
        }
    }
}
