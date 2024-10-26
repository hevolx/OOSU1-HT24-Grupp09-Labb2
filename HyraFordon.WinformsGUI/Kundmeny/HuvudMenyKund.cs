using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class HuvudMenyKund : Form
    {
        // Egenskaper
        private MenyKontext menyKontext;
        private string historikText;
        private string personUppgifterText;
        public Användare inloggadAnvändare;

        // Konstruktor
        public HuvudMenyKund(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            inloggadAnvändare = menyKontext.session.Användare;
            personUppgifterText = $"Mejladress: {inloggadAnvändare.MejlAdress}\nNamn: {inloggadAnvändare.FörNamn} {inloggadAnvändare.EfterNamn}\nAccess: {inloggadAnvändare.AccessNivå}";
            InitializeComponent();
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen visaPersonuppgifterButton. 
        /// Visar användarens personuppgifter om de finns tillgängliga.
        /// </summary>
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

        /// <summary>
        /// Hanterar klickhändelsen för knappen hyraFordonButton. 
        /// Öppnar ett nytt fönster med som visar stationer.
        /// </summary>
        private void hyraFordonButton_Click(object sender, EventArgs e)
        {
            StationMeny StationMeny = new StationMeny(menyKontext);
            StationMeny.Show();
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen visaHyreshistorikButton.
        /// Visar hyreshistoriken för den inloggade användaren om splänge den inte är lika med 0.
        /// </summary>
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
