using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders_notu_projesi
{
    public partial class frmAna : Form
    {
        public frmAna()
        {
            InitializeComponent();
        }
        private string acilanDosyaYolu = "";
        private void frmAna_Load(object sender, EventArgs e)
        {
            cmbDersler.SelectedIndex = 0;
            btnSil.Enabled = false;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string secilenDers = cmbDersler.Text;
            string klasorYolu = Path.Combine(Application.StartupPath, "Notlar", secilenDers);
            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }
            string dosyaAdi = DateTime.Now.ToString("dd-MM-yyyy_HH-mm") + ".rtf";
            string tamYol = Path.Combine(klasorYolu, dosyaAdi);
            try
            {
                rtbNotlar.SaveFile(tamYol, RichTextBoxStreamType.RichText);
                //silme işlemi için eklenecekler
                acilanDosyaYolu = tamYol;
                btnSil.Enabled = true;
                //------------
                MessageBox.Show($"{secilenDers} notunuz kaydedildi", "Kayıt Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu:" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAc_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Zengin metin biçimi (*.rtf)|*.rtf|Tüm dosyalar (*.*)|*.*";
            ofd.InitialDirectory = Path.Combine(Application.StartupPath, "Notlar");
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    rtbNotlar.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                    //silme işlemi için eklenecekler
                    acilanDosyaYolu = ofd.FileName;
                    btnSil.Enabled = true;
                    //------------
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu:" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(acilanDosyaYolu) && File.Exists(acilanDosyaYolu))
            {
                DialogResult onay = MessageBox.Show("Notu silmek istediğinize emin misiniz?", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        File.Delete(acilanDosyaYolu);
                        rtbNotlar.Clear();
                        btnSil.Enabled = false;
                        MessageBox.Show("Notunuz başarıyla silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu:" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Dosya bulunamadı", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Notu temizlemek istiyor musunuz?", "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                rtbNotlar.Clear();
                btnSil.Enabled = false;
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void yazıTipiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult cevap = fontDialog1.ShowDialog();
            if (cevap == DialogResult.OK)
            {
                rtbNotlar.SelectionFont = fontDialog1.Font;
            }
        }

        private void yazıRengiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult cevap = colorDialog1.ShowDialog();
            if (cevap == DialogResult.OK)
            {
                rtbNotlar.SelectionColor = colorDialog1.Color;
            }
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHakkinda formHakkinda = new frmHakkinda();
            formHakkinda.ShowDialog();
        }

        private void frmAna_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
