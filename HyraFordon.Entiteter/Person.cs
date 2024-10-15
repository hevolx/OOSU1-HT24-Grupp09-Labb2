namespace HyraFordon.Entiteter
{
    public class Person
    {
        //private int personID;
        private Användare användare { get; set; }
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        private string accessNivå { get; set; }
        public Person(Användare användare, string förNamn, string efterNamn, string accessNivå)
        {
            this.användare = användare;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
            this.accessNivå = accessNivå;
        }

        //public int PersonID
        //{
        //    get { return personID; }
        //}
        //public string AccessNivå
        //{
        //    get { return accessNivå; }
        //}

        public string FörNamn
        {
            get { return förNamn; }
        }
        public string EfterNamn
        {
            get { return efterNamn; }
        }
        public string mejlAdress
        {
            get { return användare.MejlAdress; }
        }
        public string lösenOrd
        {
            get { return användare.LösenOrd; }
        }
        public string AccessNivå
        {
            get { return accessNivå; }
            set { accessNivå = value; }
        }
    }
}
