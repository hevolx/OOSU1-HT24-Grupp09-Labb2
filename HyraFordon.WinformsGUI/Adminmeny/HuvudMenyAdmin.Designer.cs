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
            fordonListBox = new ListBox();
            fordonTextLabel = new Label();
            valdTextLabel = new Label();
            valdFordonTextLabel = new Label();
            laddaFordonButton = new Button();
            adminStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(300, 9);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(187, 32);
            huvudMenyLabel.TabIndex = 4;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // taBortFordonButton
            // 
            taBortFordonButton.Font = new Font("Segoe UI", 12F);
            taBortFordonButton.Location = new Point(593, 216);
            taBortFordonButton.Margin = new Padding(2);
            taBortFordonButton.Name = "taBortFordonButton";
            taBortFordonButton.Size = new Size(180, 40);
            taBortFordonButton.TabIndex = 7;
            taBortFordonButton.Text = "Ta bort fordon";
            taBortFordonButton.UseVisualStyleBackColor = true;
            taBortFordonButton.Click += taBortFordonButton_Click;
            // 
            // uppdateraFordonButton
            // 
            uppdateraFordonButton.Font = new Font("Segoe UI", 12F);
            uppdateraFordonButton.Location = new Point(593, 260);
            uppdateraFordonButton.Margin = new Padding(2);
            uppdateraFordonButton.Name = "uppdateraFordonButton";
            uppdateraFordonButton.Size = new Size(180, 40);
            uppdateraFordonButton.TabIndex = 6;
            uppdateraFordonButton.Text = "Uppdatera fordon";
            uppdateraFordonButton.UseVisualStyleBackColor = true;
            uppdateraFordonButton.Click += uppdateraFordonButton_Click;
            // 
            // läggaTillFordonButton
            // 
            läggaTillFordonButton.Font = new Font("Segoe UI", 12F);
            läggaTillFordonButton.Location = new Point(593, 170);
            läggaTillFordonButton.Margin = new Padding(2);
            läggaTillFordonButton.Name = "läggaTillFordonButton";
            läggaTillFordonButton.Size = new Size(180, 40);
            läggaTillFordonButton.TabIndex = 5;
            läggaTillFordonButton.Text = "Lägga till fordon";
            läggaTillFordonButton.UseVisualStyleBackColor = true;
            läggaTillFordonButton.Click += läggaTillFordonButton_Click;
            // 
            // adminStatusStrip
            // 
            adminStatusStrip.ImageScalingSize = new Size(24, 24);
            adminStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadAdminLabel });
            adminStatusStrip.Location = new Point(0, 439);
            adminStatusStrip.Name = "adminStatusStrip";
            adminStatusStrip.Padding = new Padding(1, 0, 10, 0);
            adminStatusStrip.Size = new Size(784, 22);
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
            // fordonListBox
            // 
            fordonListBox.FormattingEnabled = true;
            fordonListBox.ItemHeight = 21;
            fordonListBox.Location = new Point(144, 60);
            fordonListBox.Name = "fordonListBox";
            fordonListBox.Size = new Size(427, 319);
            fordonListBox.TabIndex = 9;
            fordonListBox.SelectedIndexChanged += fordonListBox_SelectedIndexChanged;
            // 
            // fordonTextLabel
            // 
            fordonTextLabel.AutoSize = true;
            fordonTextLabel.Location = new Point(75, 60);
            fordonTextLabel.Name = "fordonTextLabel";
            fordonTextLabel.Size = new Size(63, 21);
            fordonTextLabel.TabIndex = 10;
            fordonTextLabel.Text = "Fordon:";
            // 
            // valdTextLabel
            // 
            valdTextLabel.AutoSize = true;
            valdTextLabel.Location = new Point(95, 382);
            valdTextLabel.Name = "valdTextLabel";
            valdTextLabel.Size = new Size(43, 21);
            valdTextLabel.TabIndex = 11;
            valdTextLabel.Text = "Vald:";
            // 
            // valdFordonTextLabel
            // 
            valdFordonTextLabel.AutoSize = true;
            valdFordonTextLabel.Location = new Point(144, 382);
            valdFordonTextLabel.Name = "valdFordonTextLabel";
            valdFordonTextLabel.Size = new Size(17, 21);
            valdFordonTextLabel.TabIndex = 12;
            valdFordonTextLabel.Text = "?";
            // 
            // laddaFordonButton
            // 
            laddaFordonButton.Font = new Font("Segoe UI", 12F);
            laddaFordonButton.Location = new Point(593, 304);
            laddaFordonButton.Margin = new Padding(2);
            laddaFordonButton.Name = "laddaFordonButton";
            laddaFordonButton.Size = new Size(180, 40);
            laddaFordonButton.TabIndex = 13;
            laddaFordonButton.Text = "Ladda fordon";
            laddaFordonButton.UseVisualStyleBackColor = true;
            // 
            // huvudMenyAdminForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(laddaFordonButton);
            Controls.Add(valdFordonTextLabel);
            Controls.Add(valdTextLabel);
            Controls.Add(fordonTextLabel);
            Controls.Add(fordonListBox);
            Controls.Add(adminStatusStrip);
            Controls.Add(huvudMenyLabel);
            Controls.Add(taBortFordonButton);
            Controls.Add(uppdateraFordonButton);
            Controls.Add(läggaTillFordonButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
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
        private ListBox fordonListBox;
        private Label fordonTextLabel;
        private Label valdTextLabel;
        private Label valdFordonTextLabel;
        private Button laddaFordonButton;
    }
}