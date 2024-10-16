using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterKundForm : Form
    {
        private AnvändareKontroller användareKontroller { get; set; }
        private PersonKontroller personKontroller { get; set; }

        private string hämtaPersonuppgift;
        private Användare inloggadAnvändare;

        public personUppgifterKundForm(Användare inloggadAnvändare)
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();


            //hämtaPersonuppgift = inloggadAnvändare;

            hämtaPersonuppgift = personKontroller.VisaPersonuppgifter(inloggadAnvändare.MejlAdress);
            personUppgifterLabel.Text = hämtaPersonuppgift;

            /*
            public personUppgifterKundForm(string mejlAdress)
            {
                InitializeComponent();
                personKontroller = new PersonKontroller();


                hämtaPersonuppgift = mejlAdress;

                hämtaPersonuppgift = personKontroller.VisaPersonuppgifter(mejlAdress);
                personUppgifterLabel.Text = hämtaPersonuppgift;
            }*/
        }
    }
}
