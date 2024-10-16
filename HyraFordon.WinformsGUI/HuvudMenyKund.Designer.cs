namespace HyraFordon.WinformsGUI
{
    partial class huvudMenyKundForm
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
            huvudMenyLabel = new Label();
            åkhistorikButton = new Button();
            hyraFordonButton = new Button();
            visaPersonuppgifterButton = new Button();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadKundLabel = new ToolStripStatusLabel();
            kundStatusStrip = new StatusStrip();
            kundStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 16F);
            huvudMenyLabel.Location = new Point(260, 99);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(196, 37);
            huvudMenyLabel.TabIndex = 0;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // åkhistorikButton
            // 
            åkhistorikButton.Font = new Font("Segoe UI", 16F);
            åkhistorikButton.Location = new Point(228, 234);
            åkhistorikButton.Name = "åkhistorikButton";
            åkhistorikButton.Size = new Size(224, 38);
            åkhistorikButton.TabIndex = 3;
            åkhistorikButton.Text = "Visa åkhistorik";
            åkhistorikButton.UseVisualStyleBackColor = true;
            åkhistorikButton.Click += åkhistorikButton_Click;
            // 
            // hyraFordonButton
            // 
            hyraFordonButton.Font = new Font("Segoe UI", 16F);
            hyraFordonButton.Location = new Point(228, 152);
            hyraFordonButton.Name = "hyraFordonButton";
            hyraFordonButton.Size = new Size(224, 38);
            hyraFordonButton.TabIndex = 1;
            hyraFordonButton.Text = "Hyra fordon";
            hyraFordonButton.UseVisualStyleBackColor = true;
            hyraFordonButton.Click += hyraFordonButton_Click;
            // 
            // visaPersonuppgifterButton
            // 
            visaPersonuppgifterButton.Font = new Font("Segoe UI", 16F);
            visaPersonuppgifterButton.Location = new Point(227, 193);
            visaPersonuppgifterButton.Name = "visaPersonuppgifterButton";
            visaPersonuppgifterButton.Size = new Size(225, 38);
            visaPersonuppgifterButton.TabIndex = 2;
            visaPersonuppgifterButton.Text = "Visa personuppgifter";
            visaPersonuppgifterButton.UseVisualStyleBackColor = true;
            visaPersonuppgifterButton.Click += visaPersonuppgifterButton_Click;
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(104, 20);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadKundLabel
            // 
            inloggadKundLabel.Name = "inloggadKundLabel";
            inloggadKundLabel.Size = new Size(0, 20);
            // 
            // kundStatusStrip
            // 
            kundStatusStrip.ImageScalingSize = new Size(20, 20);
            kundStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadKundLabel });
            kundStatusStrip.Location = new Point(0, 552);
            kundStatusStrip.Name = "kundStatusStrip";
            kundStatusStrip.Size = new Size(893, 26);
            kundStatusStrip.TabIndex = 6;
            kundStatusStrip.Text = "statusStrip";
            // 
            // huvudMenyKundForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 578);
            Controls.Add(kundStatusStrip);
            Controls.Add(huvudMenyLabel);
            Controls.Add(åkhistorikButton);
            Controls.Add(visaPersonuppgifterButton);
            Controls.Add(hyraFordonButton);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "huvudMenyKundForm";
            Text = "Huvudmeny (Kund)";
            kundStatusStrip.ResumeLayout(false);
            kundStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label huvudMenyLabel;
        private Button åkhistorikButton;
        private Button hyraFordonButton;
        private Button visaPersonuppgifterButton;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadKundLabel;
        private StatusStrip kundStatusStrip;
    }
}