namespace HyraFordon.Presentationslager.Admin
{
    public class HuvudMenyAdmin : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            bool val = false;
            Console.Clear();
            Console.WriteLine("- Huvudmeny admin -");
            Console.WriteLine("1. Lägga till fordon");
            Console.WriteLine("2. Uppdatera fordon");
            Console.WriteLine("3. Ta bort fordon");
            int giltigtVal = kontext.valideringKontroller.HämtaInmatning(0);

            while (!val)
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
                        Console.WriteLine("Visa personuppgifter.");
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
