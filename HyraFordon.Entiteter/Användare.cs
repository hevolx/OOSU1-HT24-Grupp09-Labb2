namespace HyraFordon.Entiteter
{
    public class Användare
    {
        //private Person person {get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        public Användare(string mejlAdress, string lösenOrd)
        {
            //this.person = person;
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
        //public Person Person
        //{
        //    get { return person; }
        //}

    }
}
