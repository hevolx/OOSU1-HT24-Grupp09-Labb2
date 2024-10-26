using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class HuvudMenyAdmin : Form
    {
        // Egenskap
        private MenyKontext menyKontext;
        
        // Konstruktor
        public HuvudMenyAdmin(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            UppdateraListbox();
        }

        /// <summary>
        /// Klickhändelsen för att lägga till ett nytt fordon.
        /// Öppnar ett fönster för att skapa ett fordon och uppdaterar listan efter att dialogen stängts.
        /// </summary>
        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {
            SkapaFordon skapaFordonForm = new SkapaFordon(menyKontext);
            skapaFordonForm.ShowDialog();
            UppdateraListbox();
        }

        /// <summary>
        /// Klickhändelsen för att ta bort valt fordon. 
        /// Går via kontrollern och därefter uppdaterar gränssnittet.
        /// </summary>
        private void taBortFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = fordonListBox.SelectedItem as Fordon;

            if (valtFordon != null)
            {
                menyKontext.fordonKontroller.TaBortFordon(valtFordon.FordonID);
                UppdateraListbox();
            }
        }

        /// <summary>
        /// Klickhändelsen för att uppdatera valt fordon.
        /// Om ett fordon är valt, öppnas ett fönster för att uppdatera fordonets information.
        /// Om inget fordon är valt, visas ett meddelande för att uppmana användaren att göra ett val.
        /// </summary>
        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            Fordon valtFordon = fordonListBox.SelectedItem as Fordon;

            if (valtFordon != null)
            {
                UppdateraFordon uppdateraFordon = new UppdateraFordon(valtFordon, menyKontext);
                uppdateraFordon.ShowDialog();
                UppdateraListbox();
            }
            else
            {
                MessageBox.Show("Välj ett fordon att uppdatera."); // Visa meddelande om inget fordon är valt
            }
        }

        /// <summary>
        /// Uppdaterar datakällan för listboxen med den senaste listan av fordon.
        /// Metoden sätter först datakällan till null för att uppdatera listboxens visning,
        /// hämtar sedan den aktuella listan av fordon från kontrollern och sätter den som
        /// datakälla för listboxen.
        /// </summary>
        private void UppdateraListbox()
        {
            fordonListBox.DataSource = null; 
            List<Fordon> fordonsLista = menyKontext.fordonKontroller.HämtaFordon(); 
            fordonListBox.DataSource = fordonsLista; 
        }

        /// <summary>
        /// Händelsehanterare för när användaren väljer ett fordon i listboxen.
        /// Uppdaterar valdFordonLabel med den valda fordonets namn.
        /// </summary>
        private void fordonListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            valdFordonLabel.Text = fordonListBox.Text;
        }
    }
}
