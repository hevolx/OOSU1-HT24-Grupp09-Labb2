using HyraFordon.Affärslager;
using HyraFordon.WinformsGUI.KundVy.HyraFordon;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        private string inloggadKund;
        private string mejlAdress;
        private string lösenOrd;
        public huvudMenyKundForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            inloggadKund = meddelande;
            inloggadKundLabel.Text = inloggadKund;

            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();

            this.mejlAdress = mejlAdress;
            
        }

        private void åkhistorikButton_Click(object sender, EventArgs e)
        {

        }

        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {
            personUppgifterForm personUppgifter = new($"{mejlAdress}");
            personUppgifter.Show();
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            visaStationerForm hyraFordon = new visaStationerForm();
            hyraFordon.Show();
        }
    }
}
