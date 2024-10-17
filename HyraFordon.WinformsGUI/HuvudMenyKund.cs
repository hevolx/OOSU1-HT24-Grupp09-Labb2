using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        private Användare inloggadAnvändare { get; set; }
        private PersonKontroller personKontroller { get; set; }
        private string inloggadMeddelande { get; set; }

        public huvudMenyKundForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            inloggadMeddelande = meddelande;
            inloggadKundLabel.Text = inloggadMeddelande;


            personKontroller = new PersonKontroller();
            inloggadAnvändare = personKontroller.HämtaAnvändare(mejlAdress);
            this.inloggadAnvändare.MejlAdress = mejlAdress;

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
            personUppgifterKundForm personUppgifter = new personUppgifterKundForm(inloggadAnvändare, inloggadMeddelande);
            personUppgifter.Show();
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            StationMeny StationMeny = new StationMeny(inloggadAnvändare, inloggadMeddelande);
            StationMeny.Show();
        }
    }
}
