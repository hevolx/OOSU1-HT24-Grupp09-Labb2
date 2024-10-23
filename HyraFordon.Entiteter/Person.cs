namespace HyraFordon.Entiteter
{
    public class Person
    {
        private Användare användare { get; set; }
        public string förNamn { get; set; }
        public string efterNamn { get; set; }
        public Person(Användare användare, string förNamn, string efterNamn)
        {
            this.användare = användare;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
        }
        //public string FörNamn
        //{
        //    get { return förNamn; }
        //    set { förNamn = value; }
        //}
        //public string EfterNamn
        //{
        //    get { return efterNamn; }
        //    set { efterNamn = value; }
        //}
        #region "Komposition genom Användare"       
        public string AccessNivå
        {
            get { return användare.AccessNivå; }
        }
        public string mejlAdress
        {
            get { return användare.MejlAdress; }
        }
        #endregion
    }
}
