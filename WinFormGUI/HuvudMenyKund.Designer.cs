namespace WinFormGUI
{
    partial class HuvudMenyKund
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
            btnVisaPersonuppgifter = new Button();
            btnHyrFordon = new Button();
            SuspendLayout();
            // 
            // btnVisaPersonuppgifter
            // 
            btnVisaPersonuppgifter.Location = new Point(81, 100);
            btnVisaPersonuppgifter.Name = "btnVisaPersonuppgifter";
            btnVisaPersonuppgifter.Size = new Size(221, 29);
            btnVisaPersonuppgifter.TabIndex = 0;
            btnVisaPersonuppgifter.Text = "Visa personuppgifter";
            btnVisaPersonuppgifter.UseVisualStyleBackColor = true;
            btnVisaPersonuppgifter.Click += btnVisaPersonuppgifter_Click;
            // 
            // btnHyrFordon
            // 
            btnHyrFordon.Location = new Point(108, 190);
            btnHyrFordon.Name = "btnHyrFordon";
            btnHyrFordon.Size = new Size(94, 29);
            btnHyrFordon.TabIndex = 1;
            btnHyrFordon.Text = "Hyr fordon";
            btnHyrFordon.UseVisualStyleBackColor = true;
            btnHyrFordon.Click += btnHyrFordon_Click;
            // 
            // HuvudMenyKund
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHyrFordon);
            Controls.Add(btnVisaPersonuppgifter);
            Name = "HuvudMenyKund";
            Text = "HuvudMenyKund";
            ResumeLayout(false);
        }

        #endregion

        private Button btnVisaPersonuppgifter;
        private Button btnHyrFordon;
    }
}