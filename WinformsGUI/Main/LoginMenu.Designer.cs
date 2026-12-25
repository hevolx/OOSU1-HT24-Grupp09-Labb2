namespace WinformsGUI
{
    partial class LoginMenu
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
            passwordText = new TextBox();
            emailAddressText = new TextBox();
            SuspendLayout();
            // 
            // loggaInButton
            // 
            loginButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginButton.Location = new Point(310, 260);
            loginButton.Margin = new Padding(2);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(180, 40);
            loginButton.TabIndex = 1;
            loginButton.Text = "Logga in";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // lösenOrdText
            // 
            passwordText.Font = new Font("Segoe UI", 16F);
            passwordText.Location = new Point(310, 215);
            passwordText.Margin = new Padding(2);
            passwordText.Name = "passwordText";
            passwordText.PlaceholderText = "Lösenord";
            passwordText.Size = new Size(180, 36);
            passwordText.TabIndex = 3;
            passwordText.UseSystemPasswordChar = true;
            // 
            // mejlAdressText
            // 
            emailAddressText.AccessibleDescription = "";
            emailAddressText.AccessibleName = "";
            emailAddressText.Font = new Font("Segoe UI", 16F);
            emailAddressText.Location = new Point(310, 170);
            emailAddressText.Margin = new Padding(2);
            emailAddressText.Name = "emailAddressText";
            emailAddressText.PlaceholderText = "Mejladress";
            emailAddressText.Size = new Size(180, 36);
            emailAddressText.TabIndex = 2;
            emailAddressText.Tag = "";
            // 
            // LoggaInMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(loginButton);
            Controls.Add(passwordText);
            Controls.Add(emailAddressText);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "LoginMenu";
            Text = "Logga in";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginButton;
        private TextBox passwordText;
        private TextBox emailAddressText;
    }
}