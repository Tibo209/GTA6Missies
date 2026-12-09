namespace GTA6Missies
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSelecteer = new Label();
            cboSpelers = new ComboBox();
            lblMissies = new Label();
            dgMissies = new DataGridView();
            btnVerwijder = new Button();
            lblVoegToe = new Label();
            lblMissienaam = new Label();
            txtMissienaam = new TextBox();
            lblSpeeltijd = new Label();
            txtSpeeltijd = new TextBox();
            lblBeloning = new Label();
            txtBeloning = new TextBox();
            btnVoegToe = new Button();
            lblStatistieken = new Label();
            lblAantal = new Label();
            lblTotaal = new Label();
            lblGemiddelde = new Label();
            ((System.ComponentModel.ISupportInitialize)dgMissies).BeginInit();
            SuspendLayout();
            // 
            // lblSelecteer
            // 
            lblSelecteer.AutoSize = true;
            lblSelecteer.Location = new Point(54, 40);
            lblSelecteer.Name = "lblSelecteer";
            lblSelecteer.Size = new Size(145, 20);
            lblSelecteer.TabIndex = 1;
            lblSelecteer.Text = "Selecteer een speler:";
            // 
            // cboSpelers
            // 
            cboSpelers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpelers.FormattingEnabled = true;
            cboSpelers.Location = new Point(57, 67);
            cboSpelers.Margin = new Padding(3, 4, 3, 4);
            cboSpelers.Name = "cboSpelers";
            cboSpelers.Size = new Size(182, 28);
            cboSpelers.TabIndex = 2;
            // 
            // lblMissies
            // 
            lblMissies.AutoSize = true;
            lblMissies.Location = new Point(54, 127);
            lblMissies.Name = "lblMissies";
            lblMissies.Size = new Size(134, 20);
            lblMissies.TabIndex = 3;
            lblMissies.Text = "Volbrachte missies:";
            // 
            // dgMissies
            // 
            dgMissies.AllowUserToAddRows = false;
            dgMissies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgMissies.Location = new Point(57, 153);
            dgMissies.Margin = new Padding(3, 4, 3, 4);
            dgMissies.Name = "dgMissies";
            dgMissies.RowHeadersWidth = 51;
            dgMissies.Size = new Size(514, 333);
            dgMissies.TabIndex = 4;
            // 
            // btnVerwijder
            // 
            btnVerwijder.Location = new Point(57, 507);
            btnVerwijder.Margin = new Padding(3, 4, 3, 4);
            btnVerwijder.Name = "btnVerwijder";
            btnVerwijder.Size = new Size(274, 36);
            btnVerwijder.TabIndex = 5;
            btnVerwijder.Text = "Verwijder de geselecteerde missie";
            btnVerwijder.UseVisualStyleBackColor = true;
            // 
            // lblVoegToe
            // 
            lblVoegToe.AutoSize = true;
            lblVoegToe.Location = new Point(606, 153);
            lblVoegToe.Name = "lblVoegToe";
            lblVoegToe.Size = new Size(219, 20);
            lblVoegToe.TabIndex = 6;
            lblVoegToe.Text = "Voeg een volbrachte missie toe:";
            // 
            // lblMissienaam
            // 
            lblMissienaam.AutoSize = true;
            lblMissienaam.Location = new Point(606, 204);
            lblMissienaam.Name = "lblMissienaam";
            lblMissienaam.Size = new Size(90, 20);
            lblMissienaam.TabIndex = 7;
            lblMissienaam.Text = "Missienaam:";
            // 
            // txtMissienaam
            // 
            txtMissienaam.Location = new Point(720, 200);
            txtMissienaam.Margin = new Padding(3, 4, 3, 4);
            txtMissienaam.Name = "txtMissienaam";
            txtMissienaam.Size = new Size(171, 27);
            txtMissienaam.TabIndex = 8;
            // 
            // lblSpeeltijd
            // 
            lblSpeeltijd.AutoSize = true;
            lblSpeeltijd.Location = new Point(606, 247);
            lblSpeeltijd.Name = "lblSpeeltijd";
            lblSpeeltijd.Size = new Size(110, 20);
            lblSpeeltijd.TabIndex = 9;
            lblSpeeltijd.Text = "Speeltijd (min):";
            // 
            // txtSpeeltijd
            // 
            txtSpeeltijd.Location = new Point(720, 243);
            txtSpeeltijd.Margin = new Padding(3, 4, 3, 4);
            txtSpeeltijd.Name = "txtSpeeltijd";
            txtSpeeltijd.Size = new Size(171, 27);
            txtSpeeltijd.TabIndex = 10;
            // 
            // lblBeloning
            // 
            lblBeloning.AutoSize = true;
            lblBeloning.Location = new Point(606, 289);
            lblBeloning.Name = "lblBeloning";
            lblBeloning.Size = new Size(93, 20);
            lblBeloning.TabIndex = 11;
            lblBeloning.Text = "Beloning ($):";
            // 
            // txtBeloning
            // 
            txtBeloning.Location = new Point(720, 285);
            txtBeloning.Margin = new Padding(3, 4, 3, 4);
            txtBeloning.Name = "txtBeloning";
            txtBeloning.Size = new Size(171, 27);
            txtBeloning.TabIndex = 12;
            // 
            // btnVoegToe
            // 
            btnVoegToe.Location = new Point(606, 333);
            btnVoegToe.Margin = new Padding(3, 4, 3, 4);
            btnVoegToe.Name = "btnVoegToe";
            btnVoegToe.Size = new Size(103, 36);
            btnVoegToe.TabIndex = 13;
            btnVoegToe.Text = "Voeg toe";
            btnVoegToe.UseVisualStyleBackColor = true;
            // 
            // lblStatistieken
            // 
            lblStatistieken.AutoSize = true;
            lblStatistieken.Location = new Point(606, 400);
            lblStatistieken.Name = "lblStatistieken";
            lblStatistieken.Size = new Size(88, 20);
            lblStatistieken.TabIndex = 14;
            lblStatistieken.Text = "Statistieken:";
            // 
            // lblAantal
            // 
            lblAantal.AutoSize = true;
            lblAantal.Location = new Point(606, 433);
            lblAantal.Name = "lblAantal";
            lblAantal.Size = new Size(180, 20);
            lblAantal.TabIndex = 15;
            lblAantal.Text = "Aantal volbrachte missies:";
            // 
            // lblTotaal
            // 
            lblTotaal.AutoSize = true;
            lblTotaal.Location = new Point(606, 467);
            lblTotaal.Name = "lblTotaal";
            lblTotaal.Size = new Size(114, 20);
            lblTotaal.TabIndex = 16;
            lblTotaal.Text = "Totale speeltijd:";
            // 
            // lblGemiddelde
            // 
            lblGemiddelde.AutoSize = true;
            lblGemiddelde.Location = new Point(606, 500);
            lblGemiddelde.Name = "lblGemiddelde";
            lblGemiddelde.Size = new Size(226, 20);
            lblGemiddelde.TabIndex = 17;
            lblGemiddelde.Text = "Gemiddelde speeltijd per missie:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 580);
            Controls.Add(lblGemiddelde);
            Controls.Add(lblTotaal);
            Controls.Add(lblAantal);
            Controls.Add(lblStatistieken);
            Controls.Add(btnVoegToe);
            Controls.Add(txtBeloning);
            Controls.Add(lblBeloning);
            Controls.Add(txtSpeeltijd);
            Controls.Add(lblSpeeltijd);
            Controls.Add(txtMissienaam);
            Controls.Add(lblMissienaam);
            Controls.Add(lblVoegToe);
            Controls.Add(btnVerwijder);
            Controls.Add(dgMissies);
            Controls.Add(lblMissies);
            Controls.Add(cboSpelers);
            Controls.Add(lblSelecteer);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "GTA VI - Missietracker";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgMissies).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSelecteer;
        private System.Windows.Forms.ComboBox cboSpelers;
        private System.Windows.Forms.Label lblMissies;
        private System.Windows.Forms.DataGridView dgMissies;
        private System.Windows.Forms.Button btnVerwijder;
        private System.Windows.Forms.Label lblVoegToe;
        private System.Windows.Forms.Label lblMissienaam;
        private System.Windows.Forms.TextBox txtMissienaam;
        private System.Windows.Forms.Label lblSpeeltijd;
        private System.Windows.Forms.TextBox txtSpeeltijd;
        private System.Windows.Forms.Label lblBeloning;
        private System.Windows.Forms.TextBox txtBeloning;
        private System.Windows.Forms.Button btnVoegToe;
        private System.Windows.Forms.Label lblStatistieken;
        private System.Windows.Forms.Label lblAantal;
        private System.Windows.Forms.Label lblTotaal;
        private System.Windows.Forms.Label lblGemiddelde;
    }
}
