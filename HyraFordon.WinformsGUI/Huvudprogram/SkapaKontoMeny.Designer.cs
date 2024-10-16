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
            lösenOrdLabel = new Label();
            mejlAdressText = new TextBox();
            mejlAdressLabel = new Label();
            efterNamnText = new TextBox();
            efterNamnLabel = new Label();
            förNamnText = new TextBox();
            förNamnLabel = new Label();
            dupliceradMejlAdressText = new Label();
            SuspendLayout();
            // 
            // registreraButton
            // 
            registreraButton.Location = new Point(308, 269);
            registreraButton.Name = "registreraButton";
            registreraButton.Size = new Size(127, 38);
            registreraButton.TabIndex = 23;
            registreraButton.Text = "Registrera";
            registreraButton.UseVisualStyleBackColor = true;
            registreraButton.Click += registreraButton_Click;
            // 
            // lösenOrdText
            // 
            lösenOrdText.Location = new Point(290, 224);
            lösenOrdText.Name = "lösenOrdText";
            lösenOrdText.Size = new Size(166, 36);
            lösenOrdText.TabIndex = 22;
            // 
            // lösenOrdLabel
            // 
            lösenOrdLabel.AutoSize = true;
            lösenOrdLabel.Location = new Point(185, 227);
            lösenOrdLabel.Name = "lösenOrdLabel";
            lösenOrdLabel.Size = new Size(103, 30);
            lösenOrdLabel.TabIndex = 21;
            lösenOrdLabel.Text = "Lösenord";
            // 
            // mejlAdressText
            // 
            mejlAdressText.Location = new Point(290, 178);
            mejlAdressText.Name = "mejlAdressText";
            mejlAdressText.Size = new Size(166, 36);
            mejlAdressText.TabIndex = 20;
            // 
            // mejlAdressLabel
            // 
            mejlAdressLabel.AutoSize = true;
            mejlAdressLabel.Location = new Point(170, 181);
            mejlAdressLabel.Name = "mejlAdressLabel";
            mejlAdressLabel.Size = new Size(117, 30);
            mejlAdressLabel.TabIndex = 19;
            mejlAdressLabel.Text = "Mejladress";
            // 
            // efterNamnText
            // 
            efterNamnText.Location = new Point(290, 131);
            efterNamnText.Name = "efterNamnText";
            efterNamnText.Size = new Size(166, 36);
            efterNamnText.TabIndex = 27;
            // 
            // efterNamnLabel
            // 
            efterNamnLabel.AutoSize = true;
            efterNamnLabel.Location = new Point(176, 134);
            efterNamnLabel.Name = "efterNamnLabel";
            efterNamnLabel.Size = new Size(112, 30);
            efterNamnLabel.TabIndex = 26;
            efterNamnLabel.Text = "Efternamn";
            // 
            // förNamnText
            // 
            förNamnText.Location = new Point(290, 85);
            förNamnText.Name = "förNamnText";
            förNamnText.Size = new Size(166, 36);
            förNamnText.TabIndex = 25;
            // 
            // förNamnLabel
            // 
            förNamnLabel.AutoSize = true;
            förNamnLabel.Location = new Point(189, 88);
            förNamnLabel.Name = "förNamnLabel";
            förNamnLabel.Size = new Size(99, 30);
            förNamnLabel.TabIndex = 24;
            förNamnLabel.Text = "Förnamn";
            // 
            // dupliceradMejlAdressText
            // 
            dupliceradMejlAdressText.AutoSize = true;
            dupliceradMejlAdressText.Location = new Point(51, 383);
            dupliceradMejlAdressText.Name = "dupliceradMejlAdressText";
            dupliceradMejlAdressText.Size = new Size(0, 30);
            dupliceradMejlAdressText.TabIndex = 28;
            // 
            // skapaKontoMenyForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(dupliceradMejlAdressText);
            Controls.Add(efterNamnText);
            Controls.Add(efterNamnLabel);
            Controls.Add(förNamnText);
            Controls.Add(förNamnLabel);
            Controls.Add(registreraButton);
            Controls.Add(lösenOrdText);
            Controls.Add(lösenOrdLabel);
            Controls.Add(mejlAdressText);
            Controls.Add(mejlAdressLabel);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(6);
            Name = "skapaKontoMenyForm";
            Text = "Skapa konto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registreraButton;
        private TextBox lösenOrdText;
        private Label lösenOrdLabel;
        private TextBox mejlAdressText;
        private Label mejlAdressLabel;
        private TextBox efterNamnText;
        private Label efterNamnLabel;
        private TextBox förNamnText;
        private Label förNamnLabel;
        private Label dupliceradMejlAdressText;
    }
}