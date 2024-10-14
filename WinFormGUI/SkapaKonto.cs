using HyraFordon.Datalager;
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

namespace WinFormGUI
{
    public partial class SkapaKonto : Form
    {
        public string Förnamn { get; private set; }
        public string Efternamn { get; private set; }
        public string MejlAdress { get; private set; }
        public string Lösenord { get; private set; }

        public SkapaKonto()
        {
            InitializeComponent();
        }

        private void btnSkapaKonto_Click(object sender, EventArgs e)
        {
            // Hämta inmatade värden
            Förnamn = txtFörnamn.Text;
            Efternamn = txtEfternamn.Text;
            MejlAdress = txtMejladress.Text;
            Lösenord = txtSkapaLösenord.Text;

            // Kontrollera att alla fält är ifyllda
            if (string.IsNullOrEmpty(Förnamn) || string.IsNullOrEmpty(Efternamn) ||
                string.IsNullOrEmpty(MejlAdress) || string.IsNullOrEmpty(Lösenord))
            {
                MessageBox.Show("Alla fält måste vara ifyllda!");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
