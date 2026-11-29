using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();
        private Not seciliNot;
        private bool listeGuncelleniyor;
        private bool depoHazir = true;
        private readonly NotDeposu depo;

        public Form1()
        {
            InitializeComponent();

            string yol = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "YMH219-NotepadApp", "notlar.xml");

            depo = new NotDeposu(yol);

            btnYeni.Click += BtnYeni_Click;
            btnKaydet.Click += BtnKaydet_Click;
            btnSil.Click += BtnSil_Click;
            btnYukle.Click += BtnYukle_Click;
            btnTxtAktar.Click += BtnTxtAktar_Click;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            Shown += (sender, e) => NotlariYukle(true);
            FormClosing += Form1_FormClosing;

            ListeyiGoster(null);
        }

        private void EditoruGoster(Not not)
        {
            seciliNot = not;
            txtBaslik.Text = not?.Baslik ?? string.Empty;
            txtIcerik.Text = not?.Icerik ?? string.Empty;

            lblTarihler.Text = not == null
                ? "Oluşturma —  Düzenleme —"
                : $"Oluşturma — {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}\n"
                  + $"Düzenleme — {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}";

            btnKaydet.Enabled = depoHazir;
            btnSil.Enabled = depoHazir && not != null;
        }

        private void ListeyiGoster(Not secim)
        {
            listeGuncelleniyor = true;

            try
            {
                lstNotlar.Items.Clear();
                lstNotlar.Items.AddRange(notlar.ToArray());
                lstNotlar.SelectedItem = secim;
            }
            finally
            {
                listeGuncelleniyor = false;
            }

            EditoruGoster(secim);
        }

        private bool DevamEdilebilirMi()
        {
            string oncekiBaslik = seciliNot?.Baslik ?? string.Empty;
            string oncekiIcerik = seciliNot?.Icerik ?? string.Empty;

            if (txtBaslik.Text == oncekiBaslik &&
                txtIcerik.Text == oncekiIcerik)
            {
                return true;
            }

            return MessageBox.Show(this,
                "Kaydedilmemiş değişiklikler var. Bunları bırakıp devam edilsin mi?",
                "Kaydedilmemiş değişiklikler",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listeGuncelleniyor)
            {
                return;
            }

            Not yeniSecim = lstNotlar.SelectedItem as Not;

            if (!DevamEdilebilirMi())
            {
                listeGuncelleniyor = true;
                lstNotlar.SelectedItem = seciliNot;
                listeGuncelleniyor = false;
                return;
            }

            EditoruGoster(yeniSecim);
        }

        private void BtnYeni_Click(object sender, EventArgs e)
        {
            if (DevamEdilebilirMi())
            {
                ListeyiGoster(null);
                txtBaslik.Focus();
            }
        }

        private bool BaslikGecerliMi()
        {
            if (!string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                return true;
            }

            MessageBox.Show(this, "Lütfen bir not başlığı yaz.",
                "Başlık gerekli", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtBaslik.Focus();
            return false;
        }

        private bool DosyaIslemi(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (Exception hata) when (
                hata is IOException ||
                hata is InvalidDataException ||
                hata is UnauthorizedAccessException ||
                hata is InvalidOperationException)
            {
                MessageBox.Show(this,
                    "Dosya işlemi tamamlanamadı.\n" + hata.Message,
                    "Dosya hatası", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!BaslikGecerliMi())
            {
                return;
            }

            DateTime simdi = DateTime.Now;

            Not aday = new Not
            {
                Baslik = txtBaslik.Text.Trim(),
                Icerik = txtIcerik.Text,
                OlusturmaTarihi = seciliNot?.OlusturmaTarihi ?? simdi,
                DuzenlemeTarihi = simdi
            };

            List<Not> yeniListe = new List<Not>(notlar);
            int index = seciliNot == null ? -1 : notlar.IndexOf(seciliNot);

            if (index < 0)
            {
                yeniListe.Add(aday);
            }
            else
            {
                yeniListe[index] = aday;
            }

            if (DosyaIslemi(() => depo.Kaydet(yeniListe)))
            {
                notlar = yeniListe;
                ListeyiGoster(aday);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                return;
            }

            DialogResult cevap = MessageBox.Show(this,
                $"“{seciliNot.Baslik}” başlıklı not silinsin mi?",
                "Notu sil", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            List<Not> yeniListe = new List<Not>(notlar);
            yeniListe.Remove(seciliNot);

            if (DosyaIslemi(() => depo.Kaydet(yeniListe)))
            {
                notlar = yeniListe;
                ListeyiGoster(null);
            }
        }

        private void NotlariYukle(bool acilis)
        {
            try
            {
                List<Not> yuklenen = depo.Yukle();
                notlar = yuklenen;
                depoHazir = true;
                ListeyiGoster(null);
            }
            catch (Exception hata) when (
                hata is IOException ||
                hata is InvalidDataException ||
                hata is UnauthorizedAccessException ||
                hata is InvalidOperationException)
            {
                bool dosyaYok = hata is FileNotFoundException ||
                    hata is DirectoryNotFoundException;

                depoHazir = dosyaYok;
                btnKaydet.Enabled = depoHazir;
                btnSil.Enabled = depoHazir && seciliNot != null;

                if (acilis && dosyaYok)
                {
                    return;
                }

                string mesaj = dosyaYok
                    ? "Henüz kayıt dosyası yok. İlk notunu kaydedince oluşacak."
                    : "Not dosyası okunamadı. Dosyayı düzeltip yeniden yükle.\n"
                      + depo.DosyaYolu + "\n" + hata.Message;

                MessageBox.Show(this, mesaj, "Dosyadan yükle",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnYukle_Click(object sender, EventArgs e)
        {
            if (DevamEdilebilirMi())
            {
                NotlariYukle(false);
            }
        }

        private void BtnTxtAktar_Click(object sender, EventArgs e)
        {
            if (!BaslikGecerliMi())
            {
                return;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = "Notu TXT olarak kaydet";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.DefaultExt = "txt";
                pencere.AddExtension = true;
                pencere.FileName = "Not.txt";

                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (!string.Equals(Path.GetExtension(pencere.FileName),
                    ".txt", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this,
                        "Dosya adını .txt uzantısıyla kaydet.",
                        "Dosya uzantısı", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string metin = txtBaslik.Text.Trim()
                    + Environment.NewLine + Environment.NewLine
                    + txtIcerik.Text;

                if (DosyaIslemi(() =>
                    File.WriteAllText(pencere.FileName, metin, Encoding.UTF8)))
                {
                    MessageBox.Show(this, "Not TXT dosyasına kaydedildi.",
                        "Kaydetme tamamlandı", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !DevamEdilebilirMi();
        }
    }
}