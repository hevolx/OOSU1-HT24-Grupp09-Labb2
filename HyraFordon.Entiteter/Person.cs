namespace HyraFordon.Entiteter
{
    public class Person
    {
        private Användare användare { get; set; }
        private string förNamn { get; set; }
        private string efterNamn { get; set; }
        public Person(Användare användare, string förNamn, string efterNamn)
        {
            this.användare = användare;
            this.förNamn = förNamn;
            this.efterNamn = efterNamn;
        }
        public string FörNamn
        {
            get { return förNamn; }
        }
        public string EfterNamn
        {
            get { return efterNamn; }
        }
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

        // Metoden nedan används inte i nuläget, men ta inte bort ifall lösenOrd behövs i framtiden av programmet

        //public string lösenOrd
        //{
        //    get { return användare.LösenOrd; }
        //}
    }
}
