namespace HyraFordon.Entiteter
{
    public class Administratör : Person
    {
        //private string accessNivå { get; set; }
        public Administratör(Användare användare, string förNamn, string efterNamn, string accessNivå)
            : base(användare, förNamn, efterNamn, accessNivå)
        {
            //this.accessNivå = accessNivå;
        }
        //public string AccessNivå
        //{
        //    get { return accessNivå; }
        //    set { accessNivå = value; }
        //}
    }
}
