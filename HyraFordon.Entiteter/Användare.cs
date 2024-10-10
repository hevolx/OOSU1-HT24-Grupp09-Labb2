namespace HyraFordon.Entiteter
{
    public class Användare
    {
        private int användarID { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        private string telefonNummer { get; set; }
        public Användare(int användarID, string mejlAdress, string lösenOrd, string telefonNummer)
        {
            this.användarID = användarID;
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
            this.telefonNummer = telefonNummer;
        }
    }
}
