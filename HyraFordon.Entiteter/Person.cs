namespace HyraFordon.Entiteter
{
    public class Person
    {
        public int personID;
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        public Person(int personID, string förNamn, string efterNamn)
        {
            this.personID = personID;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
        }
    }
}
