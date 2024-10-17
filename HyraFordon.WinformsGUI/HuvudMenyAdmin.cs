using HyraFordon.Affärslager;
using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyraFordon.WinformsGUI
{
    public partial class huvudMenyAdminForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public FordonKontroller fordonKontroller { get; set; }
        private string inloggadAdmin;
        private string mejlAdress;
        public huvudMenyAdminForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            inloggadAdmin = meddelande;
            inloggadAdminLabel.Text = inloggadAdmin;
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
            fordonKontroller = new FordonKontroller();

            this.mejlAdress = mejlAdress;
        }

        private void huvudMenyLabel_Click(object sender, EventArgs e)
        {

        }



        private void btnLäggTill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtValue.Text))
                return;
            listBoxFordon.Items.Add(txtValue.Text);
            txtValue.Clear();
            txtValue.Focus();
        }

        private void btnTaBort_Click(object sender, EventArgs e)
        {
            //if (listBoxFordon.Items.Count > 0)
            // listBoxFordon.Items.RemoveAt(listBoxFordon.SelectedIndex);
            // Hämta det valda fordonet från listboxen
            Fordon valtFordon = (Fordon)listBoxFordon.SelectedItem;

            if (valtFordon != null)
            {
                // Ta bort fordonet via kontrollern
                fordonKontroller.TaBortFordon(valtFordon.fordonId);

                // Uppdatera listbox eller andra GUI-element
                UppdateraListbox();
            }
        }

        private void btnLaddaFordon_Click(object sender, EventArgs e)
        {
            UppdateraListbox();           
        }
        private void UppdateraListbox()
        {
            listBoxFordon.DataSource = null; // Töm listboxen först
            List<Fordon> fordonsLista = fordonKontroller.HämtaFordon(); // Hämta uppdaterad lista
            listBoxFordon.DataSource = fordonsLista; // Sätt den nya listan som datakälla
            listBoxFordon.DisplayMember = ""; // Använd ToString() istället för att specificera en egenskap
            // listBoxFordon.ValueMember = "fordonId"; // Sätt ValueMember till fordonets ID
            
        }

        private void listBoxFordon_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblValue.Text = listBoxFordon.Text;
        }
    }
}
