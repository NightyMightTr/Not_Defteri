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

namespace NotDefteri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIslem_Click(object sender, EventArgs e)
        {
            string dosyaAdi = "notlarim.txt";
            string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);

            try
            {
                if (File.Exists(dosyaYolu))
                {
                    string dosyaIcerigi = File.ReadAllText(dosyaYolu);
                    rtxtNot.Text = dosyaIcerigi;

                    MessageBox.Show("Not yüklendi.", "Yükleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ((Button)sender).Text = "Kaydet";
                }
                else
                {
                    File.WriteAllText(dosyaYolu, rtxtNot.Text);

                    MessageBox.Show("Not kaydedildi.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ((Button)sender).Text = "Yükle";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string dosyaAdi = "notlarim.txt";
            string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);

            if (File.Exists(dosyaYolu))
            {
                btnIslem.Text = "Yükle";
            }
            else
            {
                btnIslem.Text = "Kaydet";
            }
        }
    }
}
