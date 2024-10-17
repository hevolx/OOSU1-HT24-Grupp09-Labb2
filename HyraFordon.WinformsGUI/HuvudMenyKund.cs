using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        public Användare inloggadAnvändare;
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        //private string inloggadKund;
        private string mejlAdress;
        //private string lösenOrd;
        public huvudMenyKundForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            //inloggadKund = meddelande;
            //inloggadKundLabel.Text = inloggadKund;       
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
            this.mejlAdress = mejlAdress;
            inloggadAnvändare = personKontroller.HämtaAnvändare(mejlAdress);
        }
        

        private void btnVisaHyreshistorik(object sender, EventArgs e)
        {
            if (inloggadAnvändare.HyresHistorik.Count == 0)
            {
                MessageBox.Show("Ingen hyreshistorik tillgänglig.");
                return;
            }

            string historikText = "Hyreshistorik:\n\n";
            foreach (var hyrning in inloggadAnvändare.HyresHistorik)
            {
                historikText += $"FordonId: {hyrning.HyrtFordon.fordonId} Kostnad: {hyrning.Kostnad} kr, Tidsperiod: {hyrning.StartTid} till {hyrning.SlutTid}\n";
            }

            MessageBox.Show(historikText);
        }

        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {
            personUppgifterKundForm personUppgifter = new personUppgifterKundForm(inloggadAnvändare);
            personUppgifter.Show();
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            StationMeny StationMeny = new StationMeny(inloggadAnvändare);
            StationMeny.Show();
        }
    }
}
