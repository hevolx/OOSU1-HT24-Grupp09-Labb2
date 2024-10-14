namespace HyraFordon.Entiteter
{
    public class Person
    {
        private int personID;
        private string förNamnText { get; set; }
        private string efterNamnText { get; set; }
        private string accessNivå { get; set; }
        public Person(int personID, string förNamn, string efterNamn, string accessNivå)
        {
            this.personID = personID;
            this.förNamnText = förNamn;
            this.efterNamnText = efterNamn;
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
        public string Namn()
        {
            return $"{förNamnText} {efterNamnText}";
        }
    }
}
