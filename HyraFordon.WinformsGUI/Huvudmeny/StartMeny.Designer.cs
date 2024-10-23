namespace HyraFordon.WinformsGUI
{
    partial class startMenyForm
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
            registreraKontoButton = new Button();
            företagLabel = new Label();
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loggaInButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loggaInButton.Location = new Point(310, 187);
            loggaInButton.Margin = new Padding(2);
            loggaInButton.Name = "loggaInButton";
            loggaInButton.Size = new Size(180, 40);
            loggaInButton.TabIndex = 1;
            loggaInButton.Text = "Logga in";
            loggaInButton.UseVisualStyleBackColor = true;
            loggaInButton.Click += LoggaInButton_Click;
            // 
            // registreraKontoButton
            // 
            registreraKontoButton.Font = new Font("Segoe UI", 12F);
            registreraKontoButton.Location = new Point(310, 233);
            registreraKontoButton.Margin = new Padding(2);
            registreraKontoButton.Name = "registreraKontoButton";
            registreraKontoButton.Size = new Size(180, 40);
            registreraKontoButton.TabIndex = 2;
            registreraKontoButton.Text = "Registrera konto";
            registreraKontoButton.UseVisualStyleBackColor = true;
            registreraKontoButton.Click += registreraKontoButton_Click;
            // 
            // företagLabel
            // 
            företagLabel.AutoSize = true;
            företagLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            företagLabel.Location = new Point(306, 137);
            företagLabel.Margin = new Padding(2, 0, 2, 0);
            företagLabel.Name = "företagLabel";
            företagLabel.Size = new Size(198, 32);
            företagLabel.TabIndex = 5;
            företagLabel.Text = "- GreenWheels -";
            // 
            // startMenyForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(företagLabel);
            Controls.Add(registreraKontoButton);
            Controls.Add(loggaInButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "startMenyForm";
            Text = "Startmeny";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loggaInButton;
        private Button registreraKontoButton;
        private Label företagLabel;
    }
}