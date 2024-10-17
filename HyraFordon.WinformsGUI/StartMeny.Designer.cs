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
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loggaInButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loggaInButton.Location = new Point(310, 187);
            loggaInButton.Margin = new Padding(2, 2, 2, 2);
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
            registreraKontoButton.Margin = new Padding(2, 2, 2, 2);
            registreraKontoButton.Name = "registreraKontoButton";
            registreraKontoButton.Size = new Size(180, 40);
            registreraKontoButton.TabIndex = 2;
            registreraKontoButton.Text = "Registrera konto";
            registreraKontoButton.UseVisualStyleBackColor = true;
            registreraKontoButton.Click += registreraKontoButton_Click;
            // 
            // startMenyForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 444);
            Controls.Add(registreraKontoButton);
            Controls.Add(loggaInButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "startMenyForm";
            Text = "Startmeny";
            ResumeLayout(false);
        }

        #endregion

        private Button loggaInButton;
        private Button registreraKontoButton;
    }
}