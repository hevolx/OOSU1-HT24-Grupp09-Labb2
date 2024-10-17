using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterKundForm : Form
    {
        private string inloggadMeddelande { get; set; }

        public personUppgifterKundForm(Användare inloggadAnvändare, string meddelande)
        {

            InitializeComponent();
            inloggadMeddelande = meddelande;
            inloggadMeddelandeLabel.Text = inloggadMeddelande;

            namnUppgifterLabel.Text = $"Namn: {inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn}";
            mejlAdressUppgifterLabel.Text = $"Mejladress: {inloggadAnvändare.MejlAdress}";
            accessUppgifterLabel.Text = $"Access: {inloggadAnvändare.AccessNivå}";
        }
    }
}
