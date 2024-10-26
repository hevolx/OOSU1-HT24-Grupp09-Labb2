namespace HyraFordon.WinformsGUI
{
    partial class FordonMeny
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
            listBoxFordon = new ListBox();
            hyrButton = new Button();
            avslutaHyrningButton = new Button();
            huvudMenyLabel = new Label();
            adminLabel = new Label();
            SuspendLayout();
            // 
            // listBoxFordon
            // 
            listBoxFordon.FormattingEnabled = true;
            listBoxFordon.ItemHeight = 21;
            listBoxFordon.Location = new Point(50, 65);
            listBoxFordon.Name = "listBoxFordon";
            listBoxFordon.Size = new Size(680, 214);
            listBoxFordon.TabIndex = 0;
            // 
            // hyrButton
            // 
            hyrButton.Location = new Point(198, 394);
            hyrButton.Name = "hyrButton";
            hyrButton.Size = new Size(179, 40);
            hyrButton.TabIndex = 1;
            hyrButton.Text = "Hyr";
            hyrButton.UseVisualStyleBackColor = true;
            hyrButton.Click += hyrButton_Click;
            // 
            // avslutaHyrningButton
            // 
            avslutaHyrningButton.Location = new Point(418, 394);
            avslutaHyrningButton.Name = "avslutaHyrningButton";
            avslutaHyrningButton.Size = new Size(180, 40);
            avslutaHyrningButton.TabIndex = 2;
            avslutaHyrningButton.Text = "Avsluta hyrning";
            avslutaHyrningButton.UseVisualStyleBackColor = true;
            avslutaHyrningButton.Click += avslutaHyrningButton_Click;
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(320, 6);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(175, 32);
            huvudMenyLabel.TabIndex = 9;
            huvudMenyLabel.Text = "- Välj fordon -";
            // 
            // adminLabel
            // 
            adminLabel.AutoSize = true;
            adminLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            adminLabel.Location = new Point(364, 38);
            adminLabel.Margin = new Padding(2, 0, 2, 0);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(82, 25);
            adminLabel.TabIndex = 14;
            adminLabel.Text = "att hyra";
            adminLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // FordonMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(huvudMenyLabel);
            Controls.Add(avslutaHyrningButton);
            Controls.Add(hyrButton);
            Controls.Add(listBoxFordon);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FordonMeny";
            Text = "FordonMeny";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxFordon;
        private Button hyrButton;
        private Button avslutaHyrningButton;
        private Label huvudMenyLabel;
        private Label adminLabel;
    }
}