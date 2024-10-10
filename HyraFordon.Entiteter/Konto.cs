namespace HyraFordon.Entiteter
{
    public class Konto
    {
        private string mejlAdress { get; set; }
        private string lösenOrd { get; set; }
        public Konto(string mejlAdress, string lösenOrd)
        {
            this.mejlAdress = mejlAdress;
            this.lösenOrd = lösenOrd;
        }
    }
}
