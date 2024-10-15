namespace HyraFordon.Entiteter
{
    public class Användare
    {
        //private Person person {get; set; }
        private Person person { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        public Användare(string mejlAdress, string lösenOrd)
        {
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
        public string LösenOrd
        {
            get { return lösenOrd; }
        }
        public string förNamn
        {
            get { return person.FörNamn; }
        }
        public string efterNamn
        {
            get { return person.EfterNamn; }
        }
        //public Person Person
        //{
        //    get { return person; }
        //}

    }
}
