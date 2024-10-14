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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WinFormGUI
{
    public partial class LoggaIn : Form
    {
        //Representerar användarens inmatade värden
        public string mejladress { get; private set; }
        public string lösenord { get; private set; }
        public LoggaIn()
        {
            InitializeComponent();
        }

        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            var användare = Databas.Instans.HämtaAnvändare(txtMejl.Text);

            if (användare != null && användare.VerifieraLösenord(txtLösenord.Text))
            {
                string accessNivå;
                if (txtLösenord.Text == "admin")
                {
                    accessNivå = "Administratör";
                }
                else { accessNivå = "Kund"; }

                Person person = null;
                switch (accessNivå)
                {
                    case "Kund":
                        HuvudMenyKund huvudMenyKund = new HuvudMenyKund();
                        huvudMenyKund.Show();
                        break;
                    case "Administratör":
                        HuvudMenyAdmin huvudMenyAdmin = new HuvudMenyAdmin();
                        huvudMenyAdmin.Show();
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
