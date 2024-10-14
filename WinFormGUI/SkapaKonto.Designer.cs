namespace WinFormGUI
{
    partial class SkapaKonto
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
            btnSkapaKonto = new Button();
            SuspendLayout();
            // 
            // btnSkapaKonto
            // 
            btnSkapaKonto.Location = new Point(593, 346);
            btnSkapaKonto.Name = "btnSkapaKonto";
            btnSkapaKonto.Size = new Size(94, 29);
            btnSkapaKonto.TabIndex = 0;
            btnSkapaKonto.Text = "Skapa Konto";
            btnSkapaKonto.UseVisualStyleBackColor = true;
            btnSkapaKonto.Click += btnSkapaKonto_Click;
            // 
            // SkapaKonto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSkapaKonto);
            Name = "SkapaKonto";
            Text = "SkapaKonto";
            ResumeLayout(false);
        }

        #endregion

        private Button btnSkapaKonto;
    }
}