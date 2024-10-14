namespace WinFormGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLoggaIn = new Button();
            btnSkapaKonto = new Button();
            SuspendLayout();
            // 
            // btnLoggaIn
            // 
            btnLoggaIn.Location = new Point(336, 186);
            btnLoggaIn.Name = "btnLoggaIn";
            btnLoggaIn.Size = new Size(195, 29);
            btnLoggaIn.TabIndex = 0;
            btnLoggaIn.Text = "Logga In";
            btnLoggaIn.UseVisualStyleBackColor = true;
            btnLoggaIn.Click += btnLoggaIn_Click;
            // 
            // btnSkapaKonto
            // 
            btnSkapaKonto.Location = new Point(336, 233);
            btnSkapaKonto.Name = "btnSkapaKonto";
            btnSkapaKonto.Size = new Size(195, 29);
            btnSkapaKonto.TabIndex = 1;
            btnSkapaKonto.Text = "Skapa Konto";
            btnSkapaKonto.UseVisualStyleBackColor = true;
            btnSkapaKonto.Click += btnSkapaKonto_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSkapaKonto);
            Controls.Add(btnLoggaIn);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoggaIn;
        private Button btnSkapaKonto;
    }
}
