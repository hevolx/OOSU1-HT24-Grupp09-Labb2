namespace HyraFordon.Presentationslager.Kund
{
    public class HuvudMenyKund : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            bool val = false;
            Console.Clear();
            Console.WriteLine("- Huvudmeny -");
            Console.WriteLine("1. Hyra fordon");
            Console.WriteLine("2. Visa personuppgifter");
            Console.WriteLine("3. Visa åkhistorik");
            int giltigtVal = kontext.valideringKontroller.HämtaInmatning(0);

            while (val == false)
            {
                switch (giltigtVal)
                {
                    case 1:
                        // Hyra fordon (detaljer måste implementeras)
                        Console.WriteLine("Hyra fordon visas här.");
                        val = true;
                        break;

                    case 2:
                        // Visa personuppgifter (detaljer måste implementeras)
                        Console.Clear();
                        Console.WriteLine("- Dina personuppgifter -");
                        val = true;
                        break;

                    case 3:
                        // Visa åkhistorik (detaljer måste implementeras)
                        Console.WriteLine("Åkhistorik visas här.");
                        val = true;
                        break;

                    default:
                        Console.WriteLine("Fel val. Försök igen.");
                        giltigtVal = kontext.valideringKontroller.HämtaInmatning(0);
                        break;
                }
            }
        }
    }
}
