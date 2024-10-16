namespace HyraFordon.WinformsGUI
{
    partial class loggaInMenyForm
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
            loggaInButton = new Button();
            lösenOrdText = new TextBox();
            lösenOrdLabel = new Label();
            mejlAdressText = new TextBox();
            mejlAdressLabel = new Label();
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loggaInButton.Font = new Font("Segoe UI", 16F);
            loggaInButton.Location = new Point(293, 270);
            loggaInButton.Name = "loggaInButton";
            loggaInButton.Size = new Size(127, 38);
            loggaInButton.TabIndex = 3;
            loggaInButton.Text = "Logga in";
            loggaInButton.UseVisualStyleBackColor = true;
            loggaInButton.Click += loggaInButton_Click;
            // 
            // lösenOrdText
            // 
            lösenOrdText.Font = new Font("Segoe UI", 16F);
            lösenOrdText.Location = new Point(275, 225);
            lösenOrdText.Name = "lösenOrdText";
            lösenOrdText.Size = new Size(166, 43);
            lösenOrdText.TabIndex = 2;
            // 
            // lösenOrdLabel
            // 
            lösenOrdLabel.AutoSize = true;
            lösenOrdLabel.Font = new Font("Segoe UI", 16F);
            lösenOrdLabel.Location = new Point(170, 228);
            lösenOrdLabel.Name = "lösenOrdLabel";
            lösenOrdLabel.Size = new Size(127, 37);
            lösenOrdLabel.TabIndex = 16;
            lösenOrdLabel.Text = "Lösenord";
            // 
            // mejlAdressText
            // 
            mejlAdressText.Font = new Font("Segoe UI", 16F);
            mejlAdressText.Location = new Point(275, 179);
            mejlAdressText.Name = "mejlAdressText";
            mejlAdressText.Size = new Size(166, 43);
            mejlAdressText.TabIndex = 1;
            // 
            // mejlAdressLabel
            // 
            mejlAdressLabel.AutoSize = true;
            mejlAdressLabel.Font = new Font("Segoe UI", 16F);
            mejlAdressLabel.Location = new Point(155, 182);
            mejlAdressLabel.Name = "mejlAdressLabel";
            mejlAdressLabel.Size = new Size(144, 37);
            mejlAdressLabel.TabIndex = 14;
            mejlAdressLabel.Text = "Mejladress";
            // 
            // loggaInMenyForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(loggaInButton);
            Controls.Add(lösenOrdText);
            Controls.Add(lösenOrdLabel);
            Controls.Add(mejlAdressText);
            Controls.Add(mejlAdressLabel);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "loggaInMenyForm";
            Text = "Logga in";
            Load += loggaInMenyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loggaInButton;
        private TextBox lösenOrdText;
        private Label lösenOrdLabel;
        private TextBox mejlAdressText;
        private Label mejlAdressLabel;
    }
}