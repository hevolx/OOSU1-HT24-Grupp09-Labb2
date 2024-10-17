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
            adminStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadAdminLabel = new ToolStripStatusLabel();
            btnLäggTill = new Button();
            txtValue = new TextBox();
            listBoxFordon = new ListBox();
            label1 = new Label();
            label2 = new Label();
            btnTaBort = new Button();
            btnLaddaFordon = new Button();
            label3 = new Label();
            lblValue = new Label();
            btnUppdateraFordon = new Button();
            adminStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 16F);
            huvudMenyLabel.Location = new Point(0, 9);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(196, 37);
            huvudMenyLabel.TabIndex = 4;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // adminStatusStrip
            // 
            adminStatusStrip.ImageScalingSize = new Size(20, 20);
            adminStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadAdminLabel });
            adminStatusStrip.Location = new Point(0, 486);
            adminStatusStrip.Name = "adminStatusStrip";
            adminStatusStrip.Size = new Size(802, 26);
            adminStatusStrip.TabIndex = 8;
            adminStatusStrip.Text = "statusStrip1";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(104, 20);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadAdminLabel
            // 
            inloggadAdminLabel.Name = "inloggadAdminLabel";
            inloggadAdminLabel.Size = new Size(0, 20);
            // 
            // btnLäggTill
            // 
            btnLäggTill.Font = new Font("Segoe UI", 10F);
            btnLäggTill.Location = new Point(597, 153);
            btnLäggTill.Name = "btnLäggTill";
            btnLäggTill.Size = new Size(147, 35);
            btnLäggTill.TabIndex = 9;
            btnLäggTill.Text = "Lägg till";
            btnLäggTill.UseVisualStyleBackColor = true;
            btnLäggTill.Click += btnLäggTill_Click;
            // 
            // txtValue
            // 
            txtValue.Font = new Font("Segoe UI", 10F);
            txtValue.Location = new Point(150, 106);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(431, 30);
            txtValue.TabIndex = 10;
            // 
            // listBoxFordon
            // 
            listBoxFordon.Font = new Font("Segoe UI", 8F);
            listBoxFordon.FormattingEnabled = true;
            listBoxFordon.ItemHeight = 17;
            listBoxFordon.Location = new Point(150, 152);
            listBoxFordon.Name = "listBoxFordon";
            listBoxFordon.Size = new Size(431, 242);
            listBoxFordon.TabIndex = 11;
            listBoxFordon.SelectedIndexChanged += listBoxFordon_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(88, 106);
            label1.Name = "label1";
            label1.Size = new Size(56, 23);
            label1.TabIndex = 12;
            label1.Text = "Value:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(76, 149);
            label2.Name = "label2";
            label2.Size = new Size(68, 23);
            label2.TabIndex = 13;
            label2.Text = "Fordon:";
            // 
            // btnTaBort
            // 
            btnTaBort.Font = new Font("Segoe UI", 10F);
            btnTaBort.Location = new Point(597, 213);
            btnTaBort.Name = "btnTaBort";
            btnTaBort.Size = new Size(147, 35);
            btnTaBort.TabIndex = 14;
            btnTaBort.Text = "Ta bort";
            btnTaBort.UseVisualStyleBackColor = true;
            btnTaBort.Click += btnTaBort_Click;
            // 
            // btnLaddaFordon
            // 
            btnLaddaFordon.Font = new Font("Segoe UI", 10F);
            btnLaddaFordon.Location = new Point(597, 265);
            btnLaddaFordon.Name = "btnLaddaFordon";
            btnLaddaFordon.Size = new Size(147, 35);
            btnLaddaFordon.TabIndex = 15;
            btnLaddaFordon.Text = "Ladda Fordon";
            btnLaddaFordon.UseVisualStyleBackColor = true;
            btnLaddaFordon.Click += btnLaddaFordon_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(66, 395);
            label3.Name = "label3";
            label3.Size = new Size(78, 23);
            label3.TabIndex = 16;
            label3.Text = "Selected:";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.Font = new Font("Segoe UI", 10F);
            lblValue.Location = new Point(150, 395);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(18, 23);
            lblValue.TabIndex = 17;
            lblValue.Text = "?";
            // 
            // btnUppdateraFordon
            // 
            btnUppdateraFordon.Font = new Font("Segoe UI", 10F);
            btnUppdateraFordon.Location = new Point(597, 338);
            btnUppdateraFordon.Name = "btnUppdateraFordon";
            btnUppdateraFordon.Size = new Size(147, 29);
            btnUppdateraFordon.TabIndex = 18;
            btnUppdateraFordon.Text = "Uppdatera";
            btnUppdateraFordon.UseVisualStyleBackColor = true;
            btnUppdateraFordon.Click += btnUppdateraFordon_Click;
            // 
            // huvudMenyAdminForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 512);
            Controls.Add(btnUppdateraFordon);
            Controls.Add(lblValue);
            Controls.Add(label3);
            Controls.Add(btnLaddaFordon);
            Controls.Add(btnTaBort);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listBoxFordon);
            Controls.Add(txtValue);
            Controls.Add(btnLäggTill);
            Controls.Add(adminStatusStrip);
            Controls.Add(huvudMenyLabel);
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
        private StatusStrip adminStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadAdminLabel;
        private Button btnLäggTill;
        private TextBox txtValue;
        private ListBox listBoxFordon;
        private Label label1;
        private Label label2;
        private Button btnTaBort;
        private Button btnLaddaFordon;
        private Label label3;
        private Label lblValue;
        private Button btnUppdateraFordon;
    }
}