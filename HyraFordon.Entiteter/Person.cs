namespace HyraFordon.Entiteter
{
    public class Person
    {
        private int personID;
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        private string accessNivå { get; set; }
        public Person(int personID, string förNamn, string efterNamn, string accessNivå)
        {
            this.personID = personID;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
            this.accessNivå = accessNivå;
        }
        public int PersonID
        {
            get { return personID; }
        }
        public string AccessNivå
        {
            get { return accessNivå; }
        }
        
        public string FörNamn
        {
            get { return förNamn; }
        }
        public string EfterNamn
        {
            get { return efterNamn; }
        }
    }
}
