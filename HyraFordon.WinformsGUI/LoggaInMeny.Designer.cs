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
            mejlAdressText = new TextBox();
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loggaInButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loggaInButton.Location = new Point(310, 260);
            loggaInButton.Margin = new Padding(2, 2, 2, 2);
            loggaInButton.Name = "loggaInButton";
            loggaInButton.Size = new Size(180, 40);
            loggaInButton.TabIndex = 3;
            loggaInButton.Text = "Logga in";
            loggaInButton.UseVisualStyleBackColor = true;
            loggaInButton.Click += loggaInButton_Click;
            // 
            // lösenOrdText
            // 
            lösenOrdText.Font = new Font("Segoe UI", 16F);
            lösenOrdText.Location = new Point(310, 215);
            lösenOrdText.Margin = new Padding(2, 2, 2, 2);
            lösenOrdText.Name = "lösenOrdText";
            lösenOrdText.PlaceholderText = "Lösenord";
            lösenOrdText.Size = new Size(180, 36);
            lösenOrdText.TabIndex = 2;
            lösenOrdText.UseSystemPasswordChar = true;
            // 
            // mejlAdressText
            // 
            mejlAdressText.AccessibleDescription = "";
            mejlAdressText.AccessibleName = "";
            mejlAdressText.Font = new Font("Segoe UI", 16F);
            mejlAdressText.Location = new Point(310, 170);
            mejlAdressText.Margin = new Padding(2, 2, 2, 2);
            mejlAdressText.Name = "mejlAdressText";
            mejlAdressText.PlaceholderText = "Mejladress";
            mejlAdressText.Size = new Size(180, 36);
            mejlAdressText.TabIndex = 1;
            mejlAdressText.Tag = "";
            // 
            // loggaInMenyForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(loggaInButton);
            Controls.Add(lösenOrdText);
            Controls.Add(mejlAdressText);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "loggaInMenyForm";
            Text = "Logga in";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loggaInButton;
        private TextBox lösenOrdText;
        private TextBox mejlAdressText;
    }
}