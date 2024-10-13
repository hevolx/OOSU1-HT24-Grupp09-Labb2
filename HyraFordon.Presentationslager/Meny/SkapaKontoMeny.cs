namespace HyraFordon.Presentationslager.Meny
{
    /// <summary>
    /// 1. Ska be användaren skriva in namn, ålder, mejladress, lösenord
    /// 2. Systemet kontrollerar om användaren är en admin eller kund
    /// </summary>
    public class SkapaKontoMeny
    {
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        private int ålder { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        private string accessNivå { get; set; }
        public SkapaKontoMeny(string förNamn, string efterNamn, int ålder, string mejlAdress, string lösenOrd, string accessNivå)
        {
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
            this.ålder = ålder;
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            this.accessNivå = accessNivå;
        }

        public string VisaPersonuppgifter()
        {
            return $"| Dina personuppgifter:\n| Namn: {förNamn} {efterNamn}, {ålder}\n| Mejladress: {mejlAdress}\n| Lösen: {lösenOrd}\n| Access: {accessNivå}";
        }
        public void SkapaKonto()
        {
            Console.Clear();

            Console.Write("| Skapa konto\n|---------------------\n| Förnamn: ");
            förNamn = Console.ReadLine();
            Console.Write("| Efternamn: ");
            efterNamn = Console.ReadLine();
            Console.Write("| Ålder: ");
            ålder = int.Parse(Console.ReadLine());
            Console.Write("| Mejladress: ");
            mejlAdress = Console.ReadLine();
            Console.Write("| Lösenord: ");
            lösenOrd = Console.ReadLine();
            if (lösenOrd == "admin")
            {
                accessNivå = "Administratör";
            }
            else { accessNivå = "Kund"; }
            //Console.Clear();
            VisaPersonuppgifter();
            Console.Write("| Klicka <enter> för att komma till start menyn\n|> ");
            Console.ReadKey();
            //Console.Clear();
        }
    }
}