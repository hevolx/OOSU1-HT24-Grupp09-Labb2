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
            SuspendLayout();
            // 
            // listBoxFordon
            // 
            listBoxFordon.FormattingEnabled = true;
            listBoxFordon.Location = new Point(148, 54);
            listBoxFordon.Name = "listBoxFordon";
            listBoxFordon.Size = new Size(532, 104);
            listBoxFordon.TabIndex = 0;
            // 
            // btnHyr
            // 
            btnHyr.Location = new Point(515, 236);
            btnHyr.Name = "btnHyr";
            btnHyr.Size = new Size(94, 29);
            btnHyr.TabIndex = 1;
            btnHyr.Text = "Hyr";
            btnHyr.UseVisualStyleBackColor = true;
            btnHyr.Click += btnHyr_Click;
            // 
            // btnAvslutaHyrning
            // 
            btnAvslutaHyrning.Location = new Point(548, 302);
            btnAvslutaHyrning.Name = "btnAvslutaHyrning";
            btnAvslutaHyrning.Size = new Size(94, 29);
            btnAvslutaHyrning.TabIndex = 2;
            btnAvslutaHyrning.Text = "Avsluta Hyrning";
            btnAvslutaHyrning.UseVisualStyleBackColor = true;
            btnAvslutaHyrning.Click += btnAvslutaHyrning_Click;
            // 
            // FordonMeny
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAvslutaHyrning);
            Controls.Add(btnHyr);
            Controls.Add(listBoxFordon);
            Name = "FordonMeny";
            Text = "FordonMeny";
            Load += FordonMeny_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxFordon;
        private Button btnHyr;
        private Button btnAvslutaHyrning;
    }
}