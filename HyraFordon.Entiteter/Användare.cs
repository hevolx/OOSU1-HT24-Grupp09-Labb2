namespace HyraFordon.Entiteter
{
    public class Användare
    {
        public Person person { get; set; }
        private int användarID { get; set; }
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        public Användare(int användarID, Person person, string mejlAdress, string lösenOrd)
        {
            this.användarID = användarID;
            this.person = person;
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
        }
        public bool VerifieraLösenord(string inmatatLösenord)
        {
            return lösenOrd == inmatatLösenord;
        }
        public void VisaPersonuppgifter()
        {
            Console.WriteLine($"Namn: {person.FörNamn} {person.EfterNamn}\nMejl: {mejlAdress}\nAccess: {person.AccessNivå}");
        }
        public string MejlAdress
        {
            get { return mejlAdress; }
        }
        public Person Person
        {
            get { return person; }
        }
        public int AnvändarID
        {
            get { return användarID; }
        }
    }
}
