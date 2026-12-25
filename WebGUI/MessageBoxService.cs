namespace WebGUI
{
    /// <summary>
    /// Motsvarighet till MessageBox.Show i WinForms.
    /// </summary>
    public class MessageBoxService
    {
        public string? Text { get; private set; }
        public string Caption { get; private set; } = "";
        public event Action? Changed;

        public void Show(string text, string caption = "")
        {
            Text = text;
            Caption = caption;
            Changed?.Invoke();
        }

        public void Close()
        {
            Text = null;
            Changed?.Invoke();
        }
    }
}
