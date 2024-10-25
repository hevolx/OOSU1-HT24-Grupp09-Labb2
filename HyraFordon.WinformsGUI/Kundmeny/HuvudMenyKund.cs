using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class HuvudMenyKund : Form
    {
        private MenyKontext menyKontext;
        private string historikText;
        private string personUppgifterText;
        public Användare inloggadAnvändare;
        public HuvudMenyKund(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;

            inloggadAnvändare = menyKontext.session.Användare;

            personUppgifterText = $"Mejladress: {inloggadAnvändare.MejlAdress}\nNamn: {inloggadAnvändare.FörNamn} {inloggadAnvändare.EfterNamn}\nAccess: {inloggadAnvändare.AccessNivå}";
            InitializeComponent();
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
            StationMeny StationMeny = new StationMeny(menyKontext);
            StationMeny.Show();
        }

        private void visaHyreshistorikButton(object sender, EventArgs e)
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
    }
}
