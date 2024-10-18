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
            UppdateraListbox();
        }
        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {
            SkapaFordon skapaFordonForm = new SkapaFordon();
            skapaFordonForm.ShowDialog(); // Öppna i en dialogruta
            UppdateraListbox();
        }

        private void taBortFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = (Fordon)fordonListBox.SelectedItem;

            if (valtFordon != null)
            {
                // Ta bort fordonet via kontrollern
                fordonKontroller.TaBortFordon(valtFordon.FordonID);

                // Uppdatera listbox eller andra GUI-element
                UppdateraListbox();
            }
        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = (Fordon)fordonListBox.SelectedItem; // Hämta valt fordon från listboxen

            if (valtFordon != null)
            {
                UppdateraFordon uppdateraFordonForm = new UppdateraFordon(valtFordon); // Skicka valt fordon till UppdateraFordon
                uppdateraFordonForm.ShowDialog(); // Använd ShowDialog för att öppna som modal dialog
                UppdateraListbox();
            }
            else
            {
                MessageBox.Show("Välj ett fordon att uppdatera."); // Visa meddelande om inget fordon är valt
            }

        }

        private void UppdateraListbox()
        {
            fordonListBox.DataSource = null; // Töm listboxen först
            List<Fordon> fordonsLista = fordonKontroller.HämtaFordon(); // Hämta uppdaterad lista
            fordonListBox.DataSource = fordonsLista; // Sätt den nya listan som datakälla
            fordonListBox.DisplayMember = ""; // Använd ToString() istället för att specificera en egenskap
                                              //fordonListBox.ValueMember = "fordonId"; // Sätt ValueMember till fordonets ID
        }

        private void fordonListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            valdFordonTextLabel.Text = fordonListBox.Text;
        }

        private void laddaFordonButton_Click(object sender, EventArgs e)
        {
            UppdateraListbox();
        }
    }
}
