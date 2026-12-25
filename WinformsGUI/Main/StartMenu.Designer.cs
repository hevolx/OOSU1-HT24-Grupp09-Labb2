namespace WinformsGUI
{
    partial class StartMenu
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
            loginButton = new Button();
            registerAccountButton = new Button();
            companyLabel = new Label();
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loginButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginButton.Location = new Point(310, 187);
            loginButton.Margin = new Padding(2);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(180, 40);
            loginButton.TabIndex = 1;
            loginButton.Text = "Logga in";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += LoginButton_Click;
            // 
            // registreraKontoButton
            // 
            registerAccountButton.Font = new Font("Segoe UI", 12F);
            registerAccountButton.Location = new Point(310, 233);
            registerAccountButton.Margin = new Padding(2);
            registerAccountButton.Name = "registerAccountButton";
            registerAccountButton.Size = new Size(180, 40);
            registerAccountButton.TabIndex = 2;
            registerAccountButton.Text = "Registrera konto";
            registerAccountButton.UseVisualStyleBackColor = true;
            registerAccountButton.Click += registerAccountButton_Click;
            // 
            // företagLabel
            // 
            companyLabel.AutoSize = true;
            companyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            companyLabel.Location = new Point(306, 137);
            companyLabel.Margin = new Padding(2, 0, 2, 0);
            companyLabel.Name = "companyLabel";
            companyLabel.Size = new Size(198, 32);
            companyLabel.TabIndex = 5;
            companyLabel.Text = "- GreenWheels -";
            // 
            // StartMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(companyLabel);
            Controls.Add(registerAccountButton);
            Controls.Add(loginButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "StartMenu";
            Text = "Startmeny";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginButton;
        private Button registerAccountButton;
        private Label companyLabel;
    }
}