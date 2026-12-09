namespace Translator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            txtKaynak = new TextBox();
            txtSonuc = new TextBox();
            lblKarakter = new Label();
            btnCevir = new Button();
            btnIptal = new Button();
            btnTemizle = new Button();
            btnKopyala = new Button();
            grpGecmis = new GroupBox();
            lstGecmis = new ListBox();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgIstek = new ToolStripProgressBar();
            grpGecmis.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynak
            //
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(12, 16);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Text = "Kaynak dil:";
            //
            // cmbKaynak
            //
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.Location = new Point(85, 12);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(180, 23);
            //
            // btnDegistir
            //
            btnDegistir.Location = new Point(320, 11);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(120, 25);
            btnDegistir.Text = "<-  Degistir  ->";
            btnDegistir.Click += btnDegistir_Click;
            //
            // lblHedef
            //
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(495, 16);
            lblHedef.Name = "lblHedef";
            lblHedef.Text = "Hedef dil:";
            //
            // cmbHedef
            //
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.Location = new Point(565, 12);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(180, 23);
            //
            // txtKaynak
            //
            txtKaynak.Font = new Font("Segoe UI", 11F);
            txtKaynak.Location = new Point(12, 45);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(362, 160);
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            //
            // txtSonuc
            //
            txtSonuc.BackColor = Color.WhiteSmoke;
            txtSonuc.Font = new Font("Segoe UI", 11F);
            txtSonuc.Location = new Point(386, 45);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(362, 160);
            //
            // lblKarakter
            //
            lblKarakter.AutoSize = true;
            lblKarakter.ForeColor = Color.DimGray;
            lblKarakter.Location = new Point(12, 210);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Text = "0 / 500 karakter";
            //
            // btnCevir
            //
            btnCevir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCevir.Location = new Point(12, 232);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(120, 32);
            btnCevir.Text = "Cevir";
            btnCevir.Click += btnCevir_Click;
            //
            // btnIptal
            //
            btnIptal.Enabled = false;
            btnIptal.Location = new Point(138, 232);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(90, 32);
            btnIptal.Text = "Iptal";
            btnIptal.Click += btnIptal_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(234, 232);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 32);
            btnTemizle.Text = "Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKopyala
            //
            btnKopyala.Location = new Point(386, 232);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(140, 32);
            btnKopyala.Text = "Ceviriyi Kopyala";
            btnKopyala.Click += btnKopyala_Click;
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lstGecmis);
            grpGecmis.Controls.Add(btnGecmisKaydet);
            grpGecmis.Controls.Add(btnGecmisTemizle);
            grpGecmis.Location = new Point(12, 278);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(736, 230);
            grpGecmis.Text = "Ceviri Gecmisi (0)";
            //
            // lstGecmis
            //
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.Location = new Point(10, 22);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(716, 169);
            lstGecmis.DoubleClick += lstGecmis_DoubleClick;
            //
            // btnGecmisKaydet
            //
            btnGecmisKaydet.Location = new Point(10, 196);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(170, 27);
            btnGecmisKaydet.Text = "Gecmisi Kaydet (.txt)";
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            //
            // btnGecmisTemizle
            //
            btnGecmisTemizle.Location = new Point(186, 196);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(130, 27);
            btnGecmisTemizle.Text = "Gecmisi Temizle";
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek });
            statusStrip.Location = new Point(0, 518);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(760, 22);
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prgIstek
            //
            prgIstek.MarqueeAnimationSpeed = 30;
            prgIstek.Name = "prgIstek";
            prgIstek.Size = new Size(120, 16);
            prgIstek.Style = ProgressBarStyle.Marquee;
            prgIstek.Visible = false;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 540);
            Controls.Add(lblKaynak);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(lblHedef);
            Controls.Add(cmbHedef);
            Controls.Add(txtKaynak);
            Controls.Add(txtSonuc);
            Controls.Add(lblKarakter);
            Controls.Add(btnCevir);
            Controls.Add(btnIptal);
            Controls.Add(btnTemizle);
            Controls.Add(btnKopyala);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Ceviri Uygulamasi (MyMemory API)";
            Load += MainForm_Load;
            grpGecmis.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private TextBox txtKaynak;
        private TextBox txtSonuc;
        private Label lblKarakter;
        private Button btnCevir;
        private Button btnIptal;
        private Button btnTemizle;
        private Button btnKopyala;
        private GroupBox grpGecmis;
        private ListBox lstGecmis;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgIstek;
    }
}
