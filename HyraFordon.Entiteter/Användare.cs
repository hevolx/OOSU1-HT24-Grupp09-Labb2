namespace HyraFordon.Entiteter
{
    public class Användare
    {
        private int användarID { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }

        public Användare(int användarID, string mejlAdress, string lösenOrd)
        {
            this.användarID = användarID;
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;  // Du kan också överväga att hasha lösenord här
        }

        // Metod för att kontrollera om lösenordet är korrekt
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;  // Jämför inmatat lösenord med det lagrade
        }

        //En property som används för att behålla mejladress privat
        public string MejlAdress
        {
            get { return mejlAdress; }
        }
    }

}
