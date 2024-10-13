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
            this.lösenOrd = lösenOrd;
        }
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }

        public string MejlAdress
        {
            get { return mejlAdress; }
        }
    }
}
