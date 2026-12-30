using System.ComponentModel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Forms
{
    // =====================================================================
    // [SOYUTLAMA + KALITIM]
    // Tüm ekleme ve düzenleme (güncelleme) formlarının ortak atası.
    // Modern üst başlık şeridi, form düzeni, Kaydet / Vazgeç butonları
    // ve doğrulama hata gösterimi burada BİR KEZ yazılır.
    //
    //                 BaseKayitForm (abstract)
    //                ┌────────┴─────────┐
    //        KisiKayitForm (abstract)   RandevuKayitForm
    //          ┌──────┴──────┐
    //   HastaKayitForm   DoktorKayitForm
    // =====================================================================
    [DesignerCategory("Code")]
    public abstract class BaseKayitForm : XtraForm
    {
        private const int EtiketX = 24;
        private const int EditorX = 175;
        private const int EditorGenislik = 285;

        // [KAPSÜLLEME] Yerleşim bilgisi private; alt sınıflar sadece AlanEkle() kullanır.
        private int _siradakiY = 82;
        private readonly LabelControl _lblBaslik;
        private readonly LabelControl _lblAciklama;

        protected BaseKayitForm(string baslik, string aciklama = "Bilgileri doldurup Kaydet butonuna tıklayınız.")
        {
            Text = baslik;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(488, 260);

            // Modern üst bilgi şeridi
            var ustSerit = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(30, 64, 175)
            };

            _lblBaslik = new LabelControl
            {
                Text = baslik,
                Location = new Point(22, 11),
                ForeColor = Color.White
            };
            _lblBaslik.Appearance.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            _lblBaslik.Appearance.ForeColor = Color.White;

            _lblAciklama = new LabelControl
            {
                Text = aciklama,
                Location = new Point(23, 37),
                ForeColor = Color.FromArgb(219, 234, 254)
            };
            _lblAciklama.Appearance.Font = new Font("Segoe UI", 8.75f);
            _lblAciklama.Appearance.ForeColor = Color.FromArgb(219, 234, 254);

            ustSerit.Controls.Add(_lblBaslik);
            ustSerit.Controls.Add(_lblAciklama);
            Controls.Add(ustSerit);
        }

        protected void BaslikGuncelle(string baslik, string aciklama)
        {
            Text = baslik;
            _lblBaslik.Text = baslik;
            _lblAciklama.Text = aciklama;
        }

        protected TEditor AlanEkle<TEditor>(string etiket, TEditor editor) where TEditor : Control
        {
            var label = new LabelControl { Text = etiket, Location = new Point(EtiketX, _siradakiY + 4) };
            label.Appearance.Font = new Font("Segoe UI Semibold", 9.25f);

            editor.Location = new Point(EditorX, _siradakiY);
            editor.Width = EditorGenislik;

            Controls.Add(label);
            Controls.Add(editor);
            _siradakiY += 36;
            return editor;
        }

        protected void FormuTamamla(string kaydetMetni = "Kaydet", SvgImage ikon = null)
        {
            var kaydet = new SimpleButton
            {
                Text = kaydetMetni,
                Size = new Size(138, 36),
                Location = new Point(EditorX, _siradakiY + 14),
                Cursor = Cursors.Hand
            };
            kaydet.ImageOptions.SvgImage = ikon ?? SvgIkonlar.Tamamla;
            kaydet.ImageOptions.SvgImageSize = new Size(16, 16);
            kaydet.Appearance.Font = new Font("Segoe UI Semibold", 9.25f);
            kaydet.Click += Kaydet_Click;

            var vazgec = new SimpleButton
            {
                Text = "Vazgeç",
                Size = new Size(138, 36),
                Location = new Point(EditorX + 147, _siradakiY + 14),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            vazgec.ImageOptions.SvgImage = SvgIkonlar.Iptal;
            vazgec.ImageOptions.SvgImageSize = new Size(16, 16);
            vazgec.Appearance.Font = new Font("Segoe UI", 9.25f);

            Controls.Add(kaydet);
            Controls.Add(vazgec);
            AcceptButton = kaydet;
            CancelButton = vazgec;
            ClientSize = new Size(488, _siradakiY + 68);
        }

        // [SOYUTLAMA] Her form kaydetme/güncelleme işini kendine göre yapmak ZORUNDA.
        protected abstract void KaydiOlustur();

        private void Kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                KaydiOlustur();   // [ÇOK BİÇİMLİLİK] Gerçek forma göre farklı kod çalışır
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IsKuraliException || ex is InvalidOperationException)
            {
                XtraMessageBox.Show(this, ex.Message, "Doğrulama / İş Kuralı Hatası",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
