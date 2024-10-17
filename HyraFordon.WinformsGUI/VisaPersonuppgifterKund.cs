using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class personUppgifterKundForm : Form
    {
        public personUppgifterKundForm(Användare inloggadAnvändare)
        {

            InitializeComponent();
            inloggadMeddelandeLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";

            namnUppgifterLabel.Text = $"Namn: {inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn}";
            mejlAdressUppgifterLabel.Text = $"Mejladress: {inloggadAnvändare.MejlAdress}";
            accessUppgifterLabel.Text = $"Access: {inloggadAnvändare.AccessNivå}";
        }
    }
}
