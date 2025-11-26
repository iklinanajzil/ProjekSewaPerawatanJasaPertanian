using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjekSewaPerawatanJasaPertanian.Views.Admin_View
{
    public partial class AdminDashboardView : Form
    {
        public AdminDashboardView()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkPengelolaanJasa_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminPengelolaanJasa adminPengelolaanJasa = new AdminPengelolaanJasa();
            adminPengelolaanJasa.Show();
            this.Hide();
        }

        private void linkTambahJasa_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminTambahJasa adminTambahJasa = new AdminTambahJasa();
            adminTambahJasa.Show();
            this.Hide();
        }

        private void linkEditJasa_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminEditJasa adminEditJasa = new AdminEditJasa();
            adminEditJasa.Show();
            this.Hide();
        }

        private void linkHapusJasa_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminHapusJasa adminHapusJasa = new AdminHapusJasa();
            adminHapusJasa.Show(); 
            this.Hide();
        }

        private void linkTransaksi_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminTransaksi adminTransaksi = new AdminTransaksi();
            adminTransaksi.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginView login = new LoginView();
            login.Show();
            this.Hide();

        }
    }
}
