namespace WinformsGUI
{
    partial class CreateAccountMenu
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
            registerButton = new Button();
            passwordText = new TextBox();
            emailAddressText = new TextBox();
            lastNameText = new TextBox();
            firstNameText = new TextBox();
            SuspendLayout();
            // 
            // registreraButton
            // 
            registerButton.Location = new Point(310, 260);
            registerButton.Margin = new Padding(2);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(180, 40);
            registerButton.TabIndex = 1;
            registerButton.Text = "Registrera";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // lösenOrdText
            // 
            passwordText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordText.Location = new Point(310, 215);
            passwordText.Margin = new Padding(2);
            passwordText.Name = "passwordText";
            passwordText.PlaceholderText = "Lösenord";
            passwordText.Size = new Size(180, 35);
            passwordText.TabIndex = 5;
            passwordText.UseSystemPasswordChar = true;
            // 
            // mejlAdressText
            // 
            emailAddressText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            emailAddressText.Location = new Point(310, 170);
            emailAddressText.Margin = new Padding(2);
            emailAddressText.Name = "emailAddressText";
            emailAddressText.PlaceholderText = "Mejladress";
            emailAddressText.Size = new Size(180, 35);
            emailAddressText.TabIndex = 4;
            // 
            // efterNamnText
            // 
            lastNameText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lastNameText.Location = new Point(310, 127);
            lastNameText.Margin = new Padding(2);
            lastNameText.Name = "lastNameText";
            lastNameText.PlaceholderText = "Efternamn";
            lastNameText.Size = new Size(180, 35);
            lastNameText.TabIndex = 3;
            // 
            // förNamnText
            // 
            firstNameText.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstNameText.Location = new Point(310, 80);
            firstNameText.Margin = new Padding(2);
            firstNameText.Name = "firstNameText";
            firstNameText.PlaceholderText = "Förnamn";
            firstNameText.Size = new Size(180, 35);
            firstNameText.TabIndex = 2;
            // 
            // SkapaKontoMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(lastNameText);
            Controls.Add(firstNameText);
            Controls.Add(registerButton);
            Controls.Add(passwordText);
            Controls.Add(emailAddressText);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CreateAccountMenu";
            Text = "Skapa konto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registerButton;
        private TextBox passwordText;
        private TextBox emailAddressText;
        private TextBox lastNameText;
        private TextBox firstNameText;
    }
}