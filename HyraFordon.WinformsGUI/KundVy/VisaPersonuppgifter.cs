using HyraFordon.Affärslager;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterForm : Form
    {
        public PersonKontroller personKontroller { get; set; }

        private string hämtaPersonuppgift;

        public personUppgifterForm(string mejlAdress)
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();


            hämtaPersonuppgift = mejlAdress;

            hämtaPersonuppgift = personKontroller.VisaPersonuppgifter(mejlAdress);
            personUppgifterLabel.Text = hämtaPersonuppgift;
        }
    }
}
