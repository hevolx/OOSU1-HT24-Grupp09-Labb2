using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterKundForm : Form
    {
        private PersonKontroller personKontroller { get; set; }
        private string hämtaPersonuppgift { get; set; }
        private string inloggadMeddelande { get; set; }
        
        public personUppgifterKundForm(Användare inloggadAnvändare, string meddelande)
        {

            InitializeComponent();
            personKontroller = new PersonKontroller();

            inloggadMeddelande = meddelande;
            inloggadMeddelandeLabel.Text = inloggadMeddelande;
            
            hämtaPersonuppgift = personKontroller.VisaPersonuppgifter(inloggadAnvändare.MejlAdress);
            personUppgifterLabel.Text = hämtaPersonuppgift;
        }
    }
}
