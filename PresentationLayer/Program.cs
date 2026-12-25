namespace PresentationLayer
{
    public class Program
    {
        static StartMenu startMenu = new StartMenu();
        private static MenuContext context = null;
        //private static SkapaKontoMeny skapaKonto = null;
        static void Main(string[] args)
        {
            context = new MenuContext();
            startMenu.ShowMenu(context);
        }
    }
}
