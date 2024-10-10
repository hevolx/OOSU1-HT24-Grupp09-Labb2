namespace HyraFordon.Entiteter
{
    public class Användare
    {
        private int användarID { get; set; }
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        public Användare(int användarID, string förNamn, string efterNamn)
        {
            this.användarID = användarID;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
        }
    }
}
