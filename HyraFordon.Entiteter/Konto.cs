namespace HyraFordon.Entiteter
{
    public class Konto
    {
        private string personID { get; set; }
        private string förNamn { get; set; }
        private string efterNamn { get; set; }

        public Konto(string personID, string förNamn, string efterNamn)
        {
            this.personID = personID;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
        }
    }
}
