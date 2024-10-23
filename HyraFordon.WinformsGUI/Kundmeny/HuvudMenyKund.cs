using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        private Användare inloggadAnvändare { get; set; }
        private PersonKontroller personKontroller { get; set; }
        private string historikText { get; set; }
        private string personUppgifterText { get; set; }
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
                MessageBox.Show("Ingen hyreshistorik tillgänglig.", "Hyreshistorik");
                return;
            }

            foreach (Hyrning hyrning in inloggadAnvändare.HyresHistorik)
            {
                historikText += $"FordonId: {hyrning.HyrtFordon.FordonID} Kostnad: {hyrning.Kostnad} kr, Tidsperiod: {hyrning.StartTid} till {hyrning.SlutTid}\n";
            }

            MessageBox.Show(historikText, "Hyreshistorik");
        }

        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {
            if (inloggadAnvändare == null)
            {
                MessageBox.Show("Inga personuppgifter tillgängliga.", "Personuppgifter");
                return;
            }

             
            personUppgifterText = $"Mejladress: {inloggadAnvändare.MejlAdress}\n" +
                    $"Namn: {inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn}\n" +
                    $"Access: {inloggadAnvändare.AccessNivå}";

            MessageBox.Show(personUppgifterText, "Personuppgifter");
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            StationMeny StationMeny = new StationMeny(inloggadAnvändare);
            StationMeny.Show();
        }
    }
}
