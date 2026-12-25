namespace WinformsGUI
{
    partial class AdminMainMenu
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
            mainMenuLabel = new Label();
            removeVehicleButton = new Button();
            updateVehicleButton = new Button();
            addVehicleButton = new Button();
            adminStatusStrip = new StatusStrip();
            selectedTextLabel = new ToolStripStatusLabel();
            selectedVehicleLabel = new ToolStripStatusLabel();
            vehicleListBox = new ListBox();
            adminLabel = new Label();
            adminStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            mainMenuLabel.AutoSize = true;
            mainMenuLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mainMenuLabel.Location = new Point(320, 6);
            mainMenuLabel.Margin = new Padding(2, 0, 2, 0);
            mainMenuLabel.Name = "mainMenuLabel";
            mainMenuLabel.Size = new Size(187, 32);
            mainMenuLabel.TabIndex = 4;
            mainMenuLabel.Text = "- Huvudmeny -";
            // 
            // taBortFordonButton
            // 
            removeVehicleButton.Font = new Font("Segoe UI", 12F);
            removeVehicleButton.Location = new Point(332, 397);
            removeVehicleButton.Margin = new Padding(2);
            removeVehicleButton.Name = "removeVehicleButton";
            removeVehicleButton.Size = new Size(180, 40);
            removeVehicleButton.TabIndex = 2;
            removeVehicleButton.Text = "Ta bort fordon";
            removeVehicleButton.UseVisualStyleBackColor = true;
            removeVehicleButton.Click += removeVehicleButton_Click;
            // 
            // uppdateraFordonButton
            // 
            updateVehicleButton.Font = new Font("Segoe UI", 12F);
            updateVehicleButton.Location = new Point(516, 397);
            updateVehicleButton.Margin = new Padding(2);
            updateVehicleButton.Name = "updateVehicleButton";
            updateVehicleButton.Size = new Size(180, 40);
            updateVehicleButton.TabIndex = 3;
            updateVehicleButton.Text = "Uppdatera fordon";
            updateVehicleButton.UseVisualStyleBackColor = true;
            updateVehicleButton.Click += updateVehicleButton_Click;
            // 
            // läggaTillFordonButton
            // 
            addVehicleButton.Font = new Font("Segoe UI", 12F);
            addVehicleButton.Location = new Point(148, 397);
            addVehicleButton.Margin = new Padding(2);
            addVehicleButton.Name = "addVehicleButton";
            addVehicleButton.Size = new Size(180, 40);
            addVehicleButton.TabIndex = 1;
            addVehicleButton.Text = "Lägga till fordon";
            addVehicleButton.UseVisualStyleBackColor = true;
            addVehicleButton.Click += addVehicleButton_Click;
            // 
            // adminStatusStrip
            // 
            adminStatusStrip.ImageScalingSize = new Size(24, 24);
            adminStatusStrip.Items.AddRange(new ToolStripItem[] { selectedTextLabel, selectedVehicleLabel });
            adminStatusStrip.Location = new Point(0, 439);
            adminStatusStrip.Name = "adminStatusStrip";
            adminStatusStrip.Padding = new Padding(1, 0, 10, 0);
            adminStatusStrip.Size = new Size(784, 22);
            adminStatusStrip.TabIndex = 8;
            adminStatusStrip.Text = "statusStrip1";
            // 
            // valdTextLabel
            // 
            selectedTextLabel.Name = "selectedTextLabel";
            selectedTextLabel.Size = new Size(35, 17);
            selectedTextLabel.Text = "Vald: ";
            // 
            // valdFordonLabel
            // 
            selectedVehicleLabel.Name = "selectedVehicleLabel";
            selectedVehicleLabel.Size = new Size(0, 17);
            // 
            // fordonListBox
            // 
            vehicleListBox.FormattingEnabled = true;
            vehicleListBox.ItemHeight = 21;
            vehicleListBox.Location = new Point(50, 65);
            vehicleListBox.Name = "vehicleListBox";
            vehicleListBox.Size = new Size(680, 214);
            vehicleListBox.TabIndex = 4;
            vehicleListBox.SelectedIndexChanged += vehicleListBox_SelectedIndexChanged;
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
            // HuvudMenyAdmin
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(vehicleListBox);
            Controls.Add(adminStatusStrip);
            Controls.Add(mainMenuLabel);
            Controls.Add(removeVehicleButton);
            Controls.Add(updateVehicleButton);
            Controls.Add(addVehicleButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "AdminMainMenu";
            Text = "Huvudmeny (Admin)";
            adminStatusStrip.ResumeLayout(false);
            adminStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label mainMenuLabel;
        private Button removeVehicleButton;
        private Button updateVehicleButton;
        private Button addVehicleButton;
        private StatusStrip adminStatusStrip;
        private ToolStripStatusLabel selectedTextLabel;
        private ToolStripStatusLabel selectedVehicleLabel;
        private ListBox vehicleListBox;
        private Label adminLabel;
    }
}