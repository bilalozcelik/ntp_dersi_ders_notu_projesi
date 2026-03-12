using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ders_notu_projesi
{
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();//aktif formu kapatır
                         // Application.Exit();//projeyi kapatır
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullanici.Text;
            string sifre = txtSifre.Text;
            if (string.IsNullOrEmpty(kullanici))
            {
                MessageBox.Show("Kullanıcı adı girin", "Uyarı");
            }
            else if (string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Şifre girin", "Uyarı");
            }
            else
            {
                if(kullanici=="admin" && sifre=="1234")
                {
                    frmAna formAna=new frmAna();
                    formAna.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Giriş Başarısız","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

        }
    }
}
