namespace HyraFordon.Entiteter
{
    public class Kund : Person
    {
        //private string accessNivå { get; set; }
        public Kund(Användare användare, string förNamn, string efterNamn)
            : base(användare, förNamn, efterNamn)
        {
            //this.accessNivå = accessNivå;
        }

        //public string AccessNivå
        //{
        //    get { return accessNivå; } 
        //    set {  accessNivå = value; }
        //}
    }
}
