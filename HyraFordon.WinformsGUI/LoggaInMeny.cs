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
    public partial class loggaInMenyForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public loggaInMenyForm()
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
        }

        private void loggaInButton_Click(object sender, EventArgs e)
        {
            Användare användare = användareKontroller.HämtaAnvändaren(mejlAdressText.Text);
            
            // var användare = Databas.Instans.HämtaAnvändare(txtMejl.Text);
            
            if (användare != null && användare.VerifieraLösenord(lösenOrdText.Text))
            {
                string accessNivå;
                if (lösenOrdText.Text == "admin")
                {
                    accessNivå = "Administratör";
                }
                else { accessNivå = "Kund"; }
                //Person person = personKontroller.HämtaPerson();
                switch (accessNivå)
                {
                    case "Kund":
                        //huvudMenyKundForm skapaKund = new($"{person.FörNamn} {person.EfterNamn} | {accessNivå}");
                        //skapaKund.Show();
                        break;
                    case "Administratör":
                        huvudMenyAdminForm skapaAdmin = new("{förNamnText.Text} {efterNamnText.Text} | {accessNivå}");
                        skapaAdmin.Show();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Inloggningen misslyckades. Kontrollera mejladressen och lösenordet.");
            }
        }
    }
}
