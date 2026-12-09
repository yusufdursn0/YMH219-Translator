namespace Translator
{
    public partial class MainForm : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private readonly CeviriGecmisi gecmis = new CeviriGecmisi();

        private CancellationTokenSource iptalKaynagi;   // devam eden istegi iptal etmek icin

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            foreach (Dil dil in Dil.TumDiller())
            {
                cmbKaynak.Items.Add(dil);
                cmbHedef.Items.Add(dil);
            }
            cmbKaynak.SelectedIndex = 0;   // Turkce
            cmbHedef.SelectedIndex = 1;    // Ingilizce

            txtKaynak.MaxLength = CeviriServisi.MaksimumKarakter;
            KarakterSayisiniGuncelle();
            DurumYaz("Hazir. Metni yazip Cevir'e basin (Ctrl+Enter).");
        }

        #region Ceviri

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            await CeviriYap();
        }

        private async Task CeviriYap()
        {
            if (iptalKaynagi != null)
                return;   // zaten bir istek var

            Dil kaynak = cmbKaynak.SelectedItem as Dil;
            Dil hedef = cmbHedef.SelectedItem as Dil;

            iptalKaynagi = new CancellationTokenSource();
            IstekDurumu(true);
            DurumYaz("Ceviriliyor...");

            try
            {
                // await sayesinde istek surerken form donmuyor
                CeviriSonucu sonuc = await servis.CevirAsync(txtKaynak.Text, kaynak, hedef, iptalKaynagi.Token);

                txtSonuc.Text = sonuc.CevrilmisMetin;
                gecmis.Ekle(sonuc);
                GecmisiYenile();
                DurumYaz("Ceviri tamamlandi (" + kaynak.Ad + " -> " + hedef.Ad + "), benzerlik: %" +
                         (sonuc.Benzerlik * 100).ToString("0"));
            }
            catch (ArgumentException ex)
            {
                // kullanici girdisi hatasi
                MessageBox.Show(ex.Message, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz(ex.Message);
            }
            catch (CeviriHatasi ex)
            {
                // ag / servis hatasi
                MessageBox.Show(ex.Message, "Ceviri Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Hata: " + ex.Message);
            }
            catch (OperationCanceledException)
            {
                DurumYaz("Ceviri iptal edildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Hata: " + ex.Message);
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                IstekDurumu(false);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (iptalKaynagi != null)
                iptalKaynagi.Cancel();
        }

        // istek surerken butonlari ayarla
        private void IstekDurumu(bool devamEdiyor)
        {
            btnCevir.Enabled = !devamEdiyor;
            btnIptal.Enabled = devamEdiyor;
            btnDegistir.Enabled = !devamEdiyor;
            cmbKaynak.Enabled = !devamEdiyor;
            cmbHedef.Enabled = !devamEdiyor;
            prgIstek.Visible = devamEdiyor;
            UseWaitCursor = devamEdiyor;
        }

        #endregion

        #region Diger butonlar

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            // dilleri yer degistir, ceviri varsa onu kaynak metin yap
            int kaynakIndex = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynakIndex;

            if (txtSonuc.Text != "")
            {
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Clear();
            }
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (txtSonuc.Text == "")
                return;

            Clipboard.SetText(txtSonuc.Text);
            DurumYaz("Ceviri panoya kopyalandi.");
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtSonuc.Clear();
            txtKaynak.Focus();
        }

        private void txtKaynak_TextChanged(object sender, EventArgs e)
        {
            KarakterSayisiniGuncelle();
        }

        private void txtKaynak_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+Enter ile cevir
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnCevir.PerformClick();
            }
        }

        private void KarakterSayisiniGuncelle()
        {
            lblKarakter.Text = txtKaynak.TextLength + " / " + CeviriServisi.MaksimumKarakter + " karakter";
        }

        #endregion

        #region Gecmis

        private void GecmisiYenile()
        {
            lstGecmis.Items.Clear();
            foreach (CeviriSonucu s in gecmis.Kayitlar)
                lstGecmis.Items.Add(s);

            grpGecmis.Text = "Ceviri Gecmisi (" + gecmis.Kayitlar.Count + ")";
        }

        // gecmisten bir kayda cift tiklayinca geri yukle
        private void lstGecmis_DoubleClick(object sender, EventArgs e)
        {
            CeviriSonucu s = lstGecmis.SelectedItem as CeviriSonucu;
            if (s == null)
                return;

            cmbKaynak.SelectedIndex = Dil.TumDiller().FindIndex(d => d.Kod == s.KaynakDil.Kod);
            cmbHedef.SelectedIndex = Dil.TumDiller().FindIndex(d => d.Kod == s.HedefDil.Kod);
            txtKaynak.Text = s.KaynakMetin;
            txtSonuc.Text = s.CevrilmisMetin;
        }

        private void btnGecmisKaydet_Click(object sender, EventArgs e)
        {
            if (gecmis.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek ceviri yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyasi (*.txt)|*.txt";
                dialog.FileName = "ceviri_gecmisi_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    gecmis.DosyayaKaydet(dialog.FileName);
                    DurumYaz("Gecmis kaydedildi: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGecmisTemizle_Click(object sender, EventArgs e)
        {
            gecmis.Temizle();
            GecmisiYenile();
        }

        #endregion

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
