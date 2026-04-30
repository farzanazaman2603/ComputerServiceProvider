using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerLounge___ComputerServiceProvider
{
    public partial class CustomerHomeForm : Form
    {
        public LoginForm Lf { get; set; }
        private DataAccess Da { get; set; }
        private void AddUserControl(UserControl userControl)
        {

            userControl.Dock = DockStyle.Fill;
            panel4.Controls.Clear();
            panel4.Controls.Add(userControl);
            userControl.BringToFront();

        }
        private void PopulateCmbService()
        {
            var sql = "select * from ServiceInfo;";
            var dt = Da.ExecuteQueryTable(sql);
            int index = 0;

            while (index < dt.Rows.Count)
            {
                this.cmbService.Items.Add(dt.Rows[index][1]);
                index++;
            }

            this.cmbService.SelectedIndex = -1;

        }
        public CustomerHomeForm(string username, LoginForm lf)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.Lf = lf;
            this.lblUsername.Text = username;
            this.lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            this.PopulateCmbService();
            this.lblService.Visible = true;
        }

        private void metroPanel3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Lf.Show();
            this.Close();
        }

        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.lblService.Visible = false;
        }

        private void cmbService_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ServiceUC serviceUC = new ServiceUC(cmbService.GetItemText(cmbService.SelectedItem));
            this.AddUserControl(serviceUC);
        }
    }
}
