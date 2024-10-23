using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyKundForm : Form
    {
        public Användare inloggadAnvändare { get; set; }
        private MenyKontext kontext;
        private string historikText { get; set; }
        private string personUppgifterText { get; set; }
        public huvudMenyKundForm(MenyKontext kontext)
        {
            this.kontext = kontext;

            inloggadAnvändare = kontext.session.användare;

            personUppgifterText = $"Mejladress: {inloggadAnvändare.person.mejlAdress}\nNamn: {inloggadAnvändare.person.förNamn} {inloggadAnvändare.person.efterNamn}\nAccess: {inloggadAnvändare.person.AccessNivå}";
            InitializeComponent();
        }

        private void btnVisaHyreshistorik(object sender, EventArgs e)
        {
            if (inloggadAnvändare.HyresHistorik.Count == 0)
            {
                MessageBox.Show("Ingen hyreshistorik tillgänglig.", "Hyreshistorik");
                return;
            }

            historikText = "";
            foreach (Hyrning hyrning in inloggadAnvändare.HyresHistorik)
            {
                historikText += $"ID: {hyrning.HyrtFordon.FordonID} Kostnad: {hyrning.Kostnad}kr, Tidsperiod: {hyrning.StartTid} till {hyrning.SlutTid}\n";
            }
            MessageBox.Show(historikText, "Hyreshistorik");
        }

        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {

            if (inloggadAnvändare.MejlAdress != null)
            {
                MessageBox.Show(personUppgifterText, "Personuppgifter");
            }
            else
            {
                MessageBox.Show("Inga personuppgifter tillgängliga.", "Personuppgifter");
                return;
            }
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            StationMeny StationMeny = new StationMeny(kontext);
            StationMeny.Show();
        }
    }
}
