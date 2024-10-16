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
    public partial class HuvudMenyKund : Form
    {
        public Session session;
        public HuvudMenyKund(Session session)
        {
            InitializeComponent();
            this.session = session;
        }

        private void btnVisaPersonuppgifter_Click(object sender, EventArgs e)
        {
            // Hämta användaren från sessionen
            Användare användare = session.Användare; // Anta att Session har en Användare-property

            // Visa användarens namn och accessnivå i en meddelanderuta
            string personuppgifter = $"Namn: {användare.person.Namn()}\n" +
                                     $"Accessnivå: {användare.person.AccessNivå}";
            MessageBox.Show(personuppgifter, "Personuppgifter", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHyrFordon_Click(object sender, EventArgs e)
        {

        }
    }
}
