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
        private Användare inloggadAnvändare { get; set; }
        private string inloggadMeddelande { get; set; }
        public huvudMenyAdminForm(string mejlAdress, string meddelande)
        {
            InitializeComponent();
            inloggadMeddelande = meddelande;
            inloggadAdminLabel.Text = inloggadMeddelande;

            personKontroller = new PersonKontroller();
            inloggadAnvändare = personKontroller.HämtaAnvändare(mejlAdress);
            this.inloggadAnvändare.MejlAdress = mejlAdress;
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
