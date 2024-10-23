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
            btnHyr = new Button();
            btnAvslutaHyrning = new Button();
            inloggadStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadMeddelandeLabel = new ToolStripStatusLabel();
            huvudMenyLabel = new Label();
            adminLabel = new Label();
            inloggadStatusStrip.SuspendLayout();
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
            // btnHyr
            // 

            btnHyr.Location = new Point(198, 394);
            btnHyr.Name = "btnHyr";
            btnHyr.Size = new Size(179, 40);
            btnHyr.TabIndex = 1;
            btnHyr.Text = "Hyr";
            btnHyr.UseVisualStyleBackColor = true;
            btnHyr.Click += btnHyr_Click;
            // 
            // btnAvslutaHyrning
            // 
            btnAvslutaHyrning.Location = new Point(418, 394);
            btnAvslutaHyrning.Name = "btnAvslutaHyrning";
            btnAvslutaHyrning.Size = new Size(180, 40);
            btnAvslutaHyrning.TabIndex = 2;
            btnAvslutaHyrning.Text = "Avsluta hyrning";
            btnAvslutaHyrning.UseVisualStyleBackColor = true;
            btnAvslutaHyrning.Click += btnAvslutaHyrning_Click;
            // 
            // inloggadStatusStrip
            // 
            inloggadStatusStrip.ImageScalingSize = new Size(20, 20);
            inloggadStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadMeddelandeLabel });
            inloggadStatusStrip.Location = new Point(0, 435);
            inloggadStatusStrip.Name = "inloggadStatusStrip";
            inloggadStatusStrip.Padding = new Padding(1, 0, 18, 0);
            inloggadStatusStrip.Size = new Size(784, 26);
            inloggadStatusStrip.TabIndex = 8;
            inloggadStatusStrip.Text = "statusStrip";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(104, 20);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadMeddelandeLabel
            // 
            inloggadMeddelandeLabel.Name = "inloggadMeddelandeLabel";
            inloggadMeddelandeLabel.Size = new Size(0, 20);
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
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(huvudMenyLabel);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(btnAvslutaHyrning);
            Controls.Add(btnHyr);
            Controls.Add(listBoxFordon);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FordonMeny";
            Text = "FordonMeny";
            inloggadStatusStrip.ResumeLayout(false);
            inloggadStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxFordon;
        private Button btnHyr;
        private Button btnAvslutaHyrning;
        private StatusStrip inloggadStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadMeddelandeLabel;
        private Label huvudMenyLabel;
        private Label adminLabel;
    }
}