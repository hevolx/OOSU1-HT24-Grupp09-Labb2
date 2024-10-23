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
            valdTextLabel = new ToolStripStatusLabel();
            valdFordonLabel = new ToolStripStatusLabel();
            fordonListBox = new ListBox();
            adminLabel = new Label();
            adminStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(320, 6);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(187, 32);
            huvudMenyLabel.TabIndex = 4;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // taBortFordonButton
            // 
            taBortFordonButton.Font = new Font("Segoe UI", 12F);
            taBortFordonButton.Location = new Point(332, 397);
            taBortFordonButton.Margin = new Padding(2);
            taBortFordonButton.Name = "taBortFordonButton";
            taBortFordonButton.Size = new Size(180, 40);
            taBortFordonButton.TabIndex = 2;
            taBortFordonButton.Text = "Ta bort fordon";
            taBortFordonButton.UseVisualStyleBackColor = true;
            taBortFordonButton.Click += taBortFordonButton_Click;
            // 
            // uppdateraFordonButton
            // 
            uppdateraFordonButton.Font = new Font("Segoe UI", 12F);
            uppdateraFordonButton.Location = new Point(516, 397);
            uppdateraFordonButton.Margin = new Padding(2);
            uppdateraFordonButton.Name = "uppdateraFordonButton";
            uppdateraFordonButton.Size = new Size(180, 40);
            uppdateraFordonButton.TabIndex = 3;
            uppdateraFordonButton.Text = "Uppdatera fordon";
            uppdateraFordonButton.UseVisualStyleBackColor = true;
            uppdateraFordonButton.Click += uppdateraFordonButton_Click;
            // 
            // läggaTillFordonButton
            // 
            läggaTillFordonButton.Font = new Font("Segoe UI", 12F);
            läggaTillFordonButton.Location = new Point(148, 397);
            läggaTillFordonButton.Margin = new Padding(2);
            läggaTillFordonButton.Name = "läggaTillFordonButton";
            läggaTillFordonButton.Size = new Size(180, 40);
            läggaTillFordonButton.TabIndex = 1;
            läggaTillFordonButton.Text = "Lägga till fordon";
            läggaTillFordonButton.UseVisualStyleBackColor = true;
            läggaTillFordonButton.Click += läggaTillFordonButton_Click;
            // 
            // adminStatusStrip
            // 
            adminStatusStrip.ImageScalingSize = new Size(24, 24);
            adminStatusStrip.Items.AddRange(new ToolStripItem[] { valdTextLabel, valdFordonLabel });
            adminStatusStrip.Location = new Point(0, 439);
            adminStatusStrip.Name = "adminStatusStrip";
            adminStatusStrip.Padding = new Padding(1, 0, 10, 0);
            adminStatusStrip.Size = new Size(784, 22);
            adminStatusStrip.TabIndex = 8;
            adminStatusStrip.Text = "statusStrip1";
            // 
            // valdTextLabel
            // 
            valdTextLabel.Name = "valdTextLabel";
            valdTextLabel.Size = new Size(35, 17);
            valdTextLabel.Text = "Vald: ";
            // 
            // valdFordonLabel
            // 
            valdFordonLabel.Name = "valdFordonLabel";
            valdFordonLabel.Size = new Size(0, 17);
            // 
            // fordonListBox
            // 
            fordonListBox.FormattingEnabled = true;
            fordonListBox.ItemHeight = 21;
            fordonListBox.Location = new Point(50, 65);
            fordonListBox.Name = "fordonListBox";
            fordonListBox.Size = new Size(680, 214);
            fordonListBox.TabIndex = 4;
            fordonListBox.SelectedIndexChanged += fordonListBox_SelectedIndexChanged;
            // 
            // adminLabel
            // 
            adminLabel.AutoSize = true;
            adminLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            adminLabel.Location = new Point(364, 38);
            adminLabel.Margin = new Padding(2, 0, 2, 0);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(68, 25);
            adminLabel.TabIndex = 13;
            adminLabel.Text = "admin";
            adminLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // huvudMenyAdminForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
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
        private ToolStripStatusLabel valdTextLabel;
        private ToolStripStatusLabel valdFordonLabel;
        private ListBox fordonListBox;
        private Label adminLabel;
    }
}