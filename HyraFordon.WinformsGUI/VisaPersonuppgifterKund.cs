using HyraFordon.Affärslager;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterKundForm : Form
    {
        public PersonKontroller personKontroller { get; set; }

        private string hämtaPersonuppgift;

        public personUppgifterKundForm(string mejlAdress)
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();

            hämtaPersonuppgift = mejlAdress;

            hämtaPersonuppgift = personKontroller.HämtaPersonuppgifter(mejlAdress);
            personUppgifterLabel.Text = hämtaPersonuppgift;
        }
    }
}
