using HyraFordon.Affärslager;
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
        private string inloggadAdmin;
        private string mejlAdress;
        public huvudMenyAdminForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            inloggadAdmin = meddelande;
            inloggadAdminLabel.Text = inloggadAdmin;

            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();

            this.mejlAdress = mejlAdress;
        }

        #region "Admin egenskaper"
        private void taBortFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region "Samma som kund"
        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {
            personUppgifterForm personUppgifter = new($"{mejlAdress}");
            personUppgifter.Show();
        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void åkhistorikButton_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
