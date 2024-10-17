using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyAdminForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public FordonKontroller fordonKontroller { get; set; }
        public huvudMenyAdminForm(string mejlAdress, Användare inloggadAnvändare)
        {
            InitializeComponent();
            inloggadAdminLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";

            personKontroller = new PersonKontroller();
            fordonKontroller = new FordonKontroller();
        }

        private void huvudMenyLabel_Click(object sender, EventArgs e)
        {

        }

        private void taBortFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {

        }
    }
}
