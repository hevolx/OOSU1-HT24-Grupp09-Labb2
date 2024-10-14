using HyraFordon.Affärslager;
using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HyraFordon.WinformsGUI
{
    public partial class skapaKontoMenyForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public skapaKontoMenyForm()
        {
            InitializeComponent();
        }

        private void registreraButton_Click(object sender, EventArgs e)
        {
            string accessNivå;
            

            if (lösenOrdText.Text == "admin")
            {
                accessNivå = "Administratör";
            }
            else { accessNivå = "Kund"; }

            Person person = null;
            switch (accessNivå)
            {
                case "Kund":
                    //person = personKontroller.SkapaKund(förNamnText.Text, efterNamnText.Text, accessNivå);
                    huvudMenyKundForm skapaKund = new($"{förNamnText.Text} {efterNamnText.Text} | {accessNivå}");
                    skapaKund.Show();
                    break;
                case "Administratör":
                    //person = personKontroller.SkapaAdministratör(förNamnText.Text, efterNamnText.Text, accessNivå);
                    huvudMenyAdminForm skapaAdmin = new($"{ förNamnText.Text } {efterNamnText.Text} | {accessNivå}");
                    skapaAdmin.Show();
                    break;
            }

            //Användare användare = användareKontroller.SkapaAnvändaren(person, mejlAdressText.Text, lösenOrdText.Text);
            //Session användarSession = new Session(användare);
        }
    }
}
