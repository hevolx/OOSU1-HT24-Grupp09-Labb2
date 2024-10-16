using HyraFordon.Affärslager;
using HyraFordon.Datalager;
using HyraFordon.Entiteter;
using HyraFordon.Presentationslager;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WinFormGUI
{
    public partial class LoggaIn : Form
    {
        //Representerar användarens inmatade värden
        public string mejladress { get; private set; }
        public string lösenord { get; private set; }
        public Session session { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public LoggaIn()
        {
            InitializeComponent();
            användareKontroller = new AnvändareKontroller();
        }

        
        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            // Hämta inmatade värden
            mejladress = txtMejladress.Text; // Anta att du har en TextBox med namnet txtMejladress
            lösenord = txtLösenord.Text; // Anta att du har en TextBox med namnet txtLösenord

            // Försök logga in
            session = användareKontroller.LoggaIn(mejladress, lösenord);

            if (session != null)
            {
                if (lösenord == "admin")
                {
                    HuvudMenyAdmin huvudMenyAdmin = new HuvudMenyAdmin();
                    huvudMenyAdmin.Show();
                }

                else
                {
                    // Om inloggningen lyckades, öppna huvudsidan
                    HuvudMenyKund huvudMeny = new HuvudMenyKund(session);
                    huvudMeny.Show();
                    this.Hide(); // Stäng inloggningsfönstret
                }
                
            }
            else
            {
                MessageBox.Show("Felaktig mejladress eller lösenord.", "Inloggning misslyckades", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }   

    }
    
}
