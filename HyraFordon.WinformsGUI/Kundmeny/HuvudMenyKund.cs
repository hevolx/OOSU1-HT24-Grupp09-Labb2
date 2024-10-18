using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        private Användare inloggadAnvändare { get; set; }
        private PersonKontroller personKontroller { get; set; }
        public huvudMenyKundForm(string mejlAdress, Användare inloggadAnvändare)
        {
            InitializeComponent();
            inloggadKundLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";
            personKontroller = new PersonKontroller();
            this.inloggadAnvändare = personKontroller.HämtaAnvändare(mejlAdress);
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
                historikText += $"FordonId: {hyrning.HyrtFordon.FordonID} Kostnad: {hyrning.Kostnad} kr, Tidsperiod: {hyrning.StartTid} till {hyrning.SlutTid}\n";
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
