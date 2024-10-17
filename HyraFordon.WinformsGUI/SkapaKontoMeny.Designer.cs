namespace HyraFordon.WinformsGUI
{
    partial class skapaKontoMenyForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            registreraButton = new Button();
            lösenOrdText = new TextBox();
            mejlAdressText = new TextBox();
            efterNamnText = new TextBox();
            förNamnText = new TextBox();
            SuspendLayout();
            // 
            // registreraButton
            // 
            registreraButton.Location = new Point(310, 260);
            registreraButton.Margin = new Padding(2, 2, 2, 2);
            registreraButton.Name = "registreraButton";
            registreraButton.Size = new Size(180, 40);
            registreraButton.TabIndex = 23;
            registreraButton.Text = "Registrera";
            registreraButton.UseVisualStyleBackColor = true;
            registreraButton.Click += registreraButton_Click;
            // 
            // lösenOrdText
            // 
            lösenOrdText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lösenOrdText.Location = new Point(310, 215);
            lösenOrdText.Margin = new Padding(2, 2, 2, 2);
            lösenOrdText.Name = "lösenOrdText";
            lösenOrdText.PlaceholderText = "Lösenord";
            lösenOrdText.Size = new Size(180, 35);
            lösenOrdText.TabIndex = 22;
            lösenOrdText.UseSystemPasswordChar = true;
            // 
            // mejlAdressText
            // 
            mejlAdressText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mejlAdressText.Location = new Point(310, 170);
            mejlAdressText.Margin = new Padding(2, 2, 2, 2);
            mejlAdressText.Name = "mejlAdressText";
            mejlAdressText.PlaceholderText = "Mejladress";
            mejlAdressText.Size = new Size(180, 35);
            mejlAdressText.TabIndex = 20;
            // 
            // efterNamnText
            // 
            efterNamnText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            efterNamnText.Location = new Point(310, 127);
            efterNamnText.Margin = new Padding(2, 2, 2, 2);
            efterNamnText.Name = "efterNamnText";
            efterNamnText.PlaceholderText = "Efternamn";
            efterNamnText.Size = new Size(180, 35);
            efterNamnText.TabIndex = 27;
            // 
            // förNamnText
            // 
            förNamnText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            förNamnText.Location = new Point(310, 80);
            förNamnText.Margin = new Padding(2, 2, 2, 2);
            förNamnText.Name = "förNamnText";
            förNamnText.PlaceholderText = "Förnamn";
            förNamnText.Size = new Size(180, 35);
            förNamnText.TabIndex = 25;
            // 
            // skapaKontoMenyForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(efterNamnText);
            Controls.Add(förNamnText);
            Controls.Add(registreraButton);
            Controls.Add(lösenOrdText);
            Controls.Add(mejlAdressText);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "skapaKontoMenyForm";
            Text = "Skapa konto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registreraButton;
        private TextBox lösenOrdText;
        private TextBox mejlAdressText;
        private TextBox efterNamnText;
        private TextBox förNamnText;
    }
}