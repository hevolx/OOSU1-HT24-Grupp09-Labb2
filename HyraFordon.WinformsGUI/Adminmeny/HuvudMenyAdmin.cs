using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class HuvudMenyAdmin : Form
    {
        private MenyKontext menyKontext;
        public HuvudMenyAdmin(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            UppdateraListbox();
        }
        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {
            SkapaFordon skapaFordonForm = new SkapaFordon(menyKontext);
            skapaFordonForm.ShowDialog(); // Öppna i en dialogruta
            UppdateraListbox();
        }

        private void taBortFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = fordonListBox.SelectedItem as Fordon;

            if (valtFordon != null)
            {
                // Ta bort fordonet via kontrollern
                menyKontext.fordonKontroller.TaBortFordon(valtFordon.FordonID);

                // Uppdatera listbox eller andra GUI-element
                UppdateraListbox();
            }
        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = fordonListBox.SelectedItem as Fordon; // Hämta valt fordon från listboxen

            if (valtFordon != null)
            {
                UppdateraFordon uppdateraFordonForm = new UppdateraFordon(valtFordon, menyKontext); // Skicka valt fordon till UppdateraFordon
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
            List<Fordon> fordonsLista = menyKontext.fordonKontroller.HämtaFordon(); // Hämta uppdaterad lista
            fordonListBox.DataSource = fordonsLista; // Sätt den nya listan som datakälla
            fordonListBox.DisplayMember = ""; // Använd ToString() istället för att specificera en egenskap
                                              //fordonListBox.ValueMember = "fordonId"; // Sätt ValueMember till fordonets ID
        }

        private void fordonListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            valdFordonLabel.Text = fordonListBox.Text;
        }
    }
}
