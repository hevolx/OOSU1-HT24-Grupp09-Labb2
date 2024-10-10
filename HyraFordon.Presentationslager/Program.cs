using HyraFordon.Entiteter;
using HyraFordon.Datalager;
namespace HyraFordon.Presentationslager
{
    internal class Program
    {
        //private static SkapaKontoMeny skapaKonto = null;
        static void Main(string[] args)
        {
            Meny();
        }
        static void Meny()
        {
            bool giltigtVal = false;

            while (!giltigtVal)
            {
                Console.WriteLine("| Startmeny\n| 1. Logga in\n| 2. Skapa konto\n| 3. Avsluta");
                int menyVal = int.Parse(Console.ReadLine());
                switch (menyVal)
                {
                    case 1:
                        LoggaIn();
                        break;
                    case 2:
                        SkapaKontoMeny.SkapaKonto();
                        break;
                        
                }
            }
        }
        static void LoggaIn()
        {
            Console.WriteLine("| Välkommen in till systemet");
            
        }

    }
}
