namespace HyraFordon.Entiteter
{
    public class Användare
    {
        public Person person { get; set; }
        private int användarID { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        public string Betalningsmetod { get; set; }
        public List<Hyrning> Hyreshistorik { get; set; }
        public Användare(int användarID, Person person, string mejlAdress, string lösenOrd)
        {
            this.person = person;
            this.användarID = användarID;
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            Hyreshistorik = new List<Hyrning>();
        }
        
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }

        public string MejlAdress
        {
            get { return mejlAdress; }
        }

        public string Lösenord
        {
            get { return lösenOrd;  }
        }
        public void LäggTillHyra(Hyrning hyrning)
        {
            Hyreshistorik.Add(hyrning);
        }
    }
}
