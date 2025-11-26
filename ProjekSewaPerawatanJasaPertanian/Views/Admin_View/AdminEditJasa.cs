using ProjekSewaPerawatanJasaPertanian.Views.Admin_View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjekSewaPerawatanJasaPertanian.Views
{
    public partial class AdminEditJasa : Form
    {
        public AdminEditJasa()
        {
            InitializeComponent();
        }

        private void linkDashboard_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboardView adminDashboardView = new AdminDashboardView();
            adminDashboardView.Show();
            this.Hide();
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
            LoginView loginView = new LoginView();
            loginView.Show();
            this.Hide();
        }
    }
}
