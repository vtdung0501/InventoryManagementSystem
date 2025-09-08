using InventoryManagementSystem.Helper;
using InventoryManagementSystem.Model;
using InventoryManagementSystem.Repositories.Interfaces;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem
{
    public partial class ManageUserForm : Form
    {
        private readonly IUserRepository _userRepo;
        private readonly IAuthService _auth;
        private List<Role> _allRoles = new();

        public ManageUserForm(IUserRepository userRepo, IAuthService auth)
        {
            _userRepo = userRepo;
            _auth = auth;
            InitializeComponent();
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.CellClick += DgvUsers_CellClick;
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
                chkActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
                //clbRoles.Items.
            }
        }

        private void ManageUserForm_Load(object sender, EventArgs e)
        {
            LoadRoles();
            LoadUsers();
            //ApplyPermissionGuard();
        }

        private void ApplyPermissionGuard()
        {
            // chỉ ADMIN được quản lý tài khoản
            var isAdmin = _auth.Current?.Roles.Contains("ADMIN") == true;
            // grpEdit.Enabled = isAdmin;
            btnAdd.Enabled = isAdmin;
            btnSave.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;
            btnResetPwd.Enabled = isAdmin;
        }

        private void LoadRoles()
        {
            _allRoles = _userRepo.GetAllRoles();
            clbRoles.Items.Clear();
            foreach (var r in _allRoles)
                clbRoles.Items.Add(r.Name, false);
        }

        private void LoadUsers()
        {
            var list = _userRepo.GetAll();
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.DataSource = list;

            if (dgvUsers.Columns.Count == 0)
            {
                dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Width = 50, Visible = false });
                dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Username", Name = "Username", Width = 150 });
                dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ tên", Name = "FullName", Width = 180 });
                dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Active", Name = "IsActive", Width = 60 });
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not User u) return;

            txtUsername.Text = u.Username;
            txtFullName.Text = u.FullName;
            chkActive.Checked = u.IsActive;

            // set checked roles
            var roles = _userRepo.GetRolesByUserId(u.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                var name = clbRoles.Items[i].ToString()!;
                clbRoles.SetItemChecked(i, roles.Contains(name));
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new NewUserDialog(); // form mini: nhập Username / FullName / Password
            if (dlg.ShowDialog() != DialogResult.OK) return;

            // tạo user mới
            PasswordHelper.CreatePasswordHash(dlg.Password, out var hash, out var salt);
            var newUser = new User
            {
                Username = dlg.Username.Trim(),
                FullName = dlg.FullName,
                PasswordHash = hash,
                PasswordSalt = salt,
                IsActive = true
            };
            var id = _userRepo.Add(newUser);

            // gán role mặc định (VIEWER)
            var rid = _userRepo.GetRoleIdByName("VIEWER");
            _userRepo.SetUserRoles(id, new[] { rid });

            LoadUsers();
            MessageBox.Show("Đã tạo tài khoản.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not User u) return;

            u.FullName = txtFullName.Text?.Trim();
            u.IsActive = chkActive.Checked;
            _userRepo.Update(u);

            // cập nhật roles
            var chosenRoleIds = new List<int>();
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                if (!clbRoles.GetItemChecked(i)) continue;
                var name = clbRoles.Items[i].ToString()!;
                var rid = _allRoles.First(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Id;
                chosenRoleIds.Add(rid);
            }
            _userRepo.SetUserRoles(u.Id, chosenRoleIds);

            LoadUsers();
            MessageBox.Show("Đã lưu.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not User u) return;

            if (MessageBox.Show($"Xoá tài khoản '{u.Username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _userRepo.Delete(u.Id);
                LoadUsers();
            }
        }

        private void btnResetPwd_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not User u) return;

            using var dlg = new ResetPasswordDialog(); // form mini: nhập mật khẩu mới
            if (dlg.ShowDialog() != DialogResult.OK) return;

            _auth.ResetPassword(u.Id, dlg.NewPassword);
            MessageBox.Show("Đã đặt lại mật khẩu.");
        }
    }
}
