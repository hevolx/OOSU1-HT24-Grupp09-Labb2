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
            huvudMenyLabel.Click += huvudMenyLabel_Click;
            // 
            // taBortFordonButton
            // 
            taBortFordonButton.Font = new Font("Segoe UI", 16F);
            taBortFordonButton.Location = new Point(231, 287);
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
            uppdateraFordonButton.Location = new Point(230, 246);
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
            läggaTillFordonButton.Location = new Point(231, 205);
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
            // huvudMenyAdminForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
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
    }
}