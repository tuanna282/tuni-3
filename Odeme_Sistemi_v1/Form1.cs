using System;
using System.Windows.Forms;

namespace Odeme_Sistemi
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            odemeSecenekleri();
        }

        private void odemeSecenekleri()
        {
            cmbOdemeTipi.Items.Add("Kredi Kartı");
            cmbOdemeTipi.Items.Add("Havale/EFT");
            cmbOdemeTipi.Items.Add("Nakit");

            cmbOdemeTipi.SelectedIndex = 0;
            lblSonuc.Text = "";
        }

        private void btnode_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir tutar giriniz.");
                return;
            }

            string secim = cmbOdemeTipi.SelectedItem?.ToString() ?? "";

            if (secim == "Kredi Kartı")
            {
                decimal sonTutar = tutar + (tutar * 0.05m);
                lblSonuc.Text = $"Kredi Kartı ile ödeme alındı. Tutar: {sonTutar:0.00} TL";
            }
            else if (secim == "Havale/EFT")
            {
                decimal sonTutar = tutar - (tutar * 0.10m);
                lblSonuc.Text = $"Havale/EFT ile ödeme alındı. Tutar: {sonTutar:0.00} TL";
            }
            else if (secim == "Nakit")
            {
                decimal sonTutar = tutar;
                lblSonuc.Text = $"Nakit ödeme alındı. Tutar: {sonTutar:0.00} TL";
            }
            else
            {
                lblSonuc.Text = "Geçersiz ödeme tipi!";
            }

        }
    }
}
