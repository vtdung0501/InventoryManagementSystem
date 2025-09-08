using InventoryManagementSystem.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _auth;

        public LoginForm(IAuthService auth)
        {
            InitializeComponent();
            _auth = auth;
            this.AcceptButton = btnLogin;
            txtPassword.UseSystemPasswordChar = true;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            var user = txtUserName.Text.Trim();
            var pass = txtPassword.Text;

            var current = await _auth.LoginAsync(user, pass);
            if (current == null)
            {
                lblMsg.Text = "Sai tài khoản hoặc mật khẩu";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
