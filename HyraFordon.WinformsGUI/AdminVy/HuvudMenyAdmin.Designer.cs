namespace HyraFordon.WinformsGUI
{
    partial class huvudMenyAdminForm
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
            taBortFordonButton = new Button();
            uppdateraFordonButton = new Button();
            läggaTillFordonButton = new Button();
            adminStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadAdminLabel = new ToolStripStatusLabel();
            åkhistorikButton = new Button();
            visaPersonuppgifterButton = new Button();
            hyraFordonButton = new Button();
            adminStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 16F);
            huvudMenyLabel.Location = new Point(263, 135);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(161, 30);
            huvudMenyLabel.TabIndex = 4;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // taBortFordonButton
            // 
            taBortFordonButton.Font = new Font("Segoe UI", 16F);
            taBortFordonButton.Location = new Point(119, 287);
            taBortFordonButton.Name = "taBortFordonButton";
            taBortFordonButton.Size = new Size(224, 38);
            taBortFordonButton.TabIndex = 7;
            taBortFordonButton.Text = "Ta bort fordon";
            taBortFordonButton.UseVisualStyleBackColor = true;
            taBortFordonButton.Click += taBortFordonButton_Click;
            // 
            // uppdateraFordonButton
            // 
            uppdateraFordonButton.Font = new Font("Segoe UI", 16F);
            uppdateraFordonButton.Location = new Point(118, 246);
            uppdateraFordonButton.Name = "uppdateraFordonButton";
            uppdateraFordonButton.Size = new Size(225, 38);
            uppdateraFordonButton.TabIndex = 6;
            uppdateraFordonButton.Text = "Uppdatera fordon";
            uppdateraFordonButton.UseVisualStyleBackColor = true;
            uppdateraFordonButton.Click += uppdateraFordonButton_Click;
            // 
            // läggaTillFordonButton
            // 
            läggaTillFordonButton.Font = new Font("Segoe UI", 16F);
            läggaTillFordonButton.Location = new Point(119, 205);
            läggaTillFordonButton.Name = "läggaTillFordonButton";
            läggaTillFordonButton.Size = new Size(224, 38);
            läggaTillFordonButton.TabIndex = 5;
            läggaTillFordonButton.Text = "Lägga till fordon";
            läggaTillFordonButton.UseVisualStyleBackColor = true;
            läggaTillFordonButton.Click += läggaTillFordonButton_Click;
            // 
            // adminStatusStrip
            // 
            adminStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadAdminLabel });
            adminStatusStrip.Location = new Point(0, 439);
            adminStatusStrip.Name = "adminStatusStrip";
            adminStatusStrip.Size = new Size(684, 22);
            adminStatusStrip.TabIndex = 8;
            adminStatusStrip.Text = "statusStrip1";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(83, 17);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadAdminLabel
            // 
            inloggadAdminLabel.Name = "inloggadAdminLabel";
            inloggadAdminLabel.Size = new Size(0, 17);
            // 
            // åkhistorikButton
            // 
            åkhistorikButton.Font = new Font("Segoe UI", 16F);
            åkhistorikButton.Location = new Point(349, 287);
            åkhistorikButton.Name = "åkhistorikButton";
            åkhistorikButton.Size = new Size(224, 38);
            åkhistorikButton.TabIndex = 11;
            åkhistorikButton.Text = "Visa åkhistorik";
            åkhistorikButton.UseVisualStyleBackColor = true;
            åkhistorikButton.Click += åkhistorikButton_Click;
            // 
            // visaPersonuppgifterButton
            // 
            visaPersonuppgifterButton.Font = new Font("Segoe UI", 16F);
            visaPersonuppgifterButton.Location = new Point(348, 246);
            visaPersonuppgifterButton.Name = "visaPersonuppgifterButton";
            visaPersonuppgifterButton.Size = new Size(225, 38);
            visaPersonuppgifterButton.TabIndex = 10;
            visaPersonuppgifterButton.Text = "Visa personuppgifter";
            visaPersonuppgifterButton.UseVisualStyleBackColor = true;
            visaPersonuppgifterButton.Click += visaPersonuppgifterButton_Click;
            // 
            // hyraFordonButton
            // 
            hyraFordonButton.Font = new Font("Segoe UI", 16F);
            hyraFordonButton.Location = new Point(349, 205);
            hyraFordonButton.Name = "hyraFordonButton";
            hyraFordonButton.Size = new Size(224, 38);
            hyraFordonButton.TabIndex = 9;
            hyraFordonButton.Text = "Hyra fordon";
            hyraFordonButton.UseVisualStyleBackColor = true;
            hyraFordonButton.Click += hyraFordonButton_Click;
            // 
            // huvudMenyAdminForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(åkhistorikButton);
            Controls.Add(visaPersonuppgifterButton);
            Controls.Add(hyraFordonButton);
            Controls.Add(adminStatusStrip);
            Controls.Add(huvudMenyLabel);
            Controls.Add(taBortFordonButton);
            Controls.Add(uppdateraFordonButton);
            Controls.Add(läggaTillFordonButton);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "huvudMenyAdminForm";
            Text = "Huvudmeny (Admin)";
            adminStatusStrip.ResumeLayout(false);
            adminStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label huvudMenyLabel;
        private Button taBortFordonButton;
        private Button uppdateraFordonButton;
        private Button läggaTillFordonButton;
        private StatusStrip adminStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadAdminLabel;
        private Button åkhistorikButton;
        private Button visaPersonuppgifterButton;
        private Button hyraFordonButton;
    }
}