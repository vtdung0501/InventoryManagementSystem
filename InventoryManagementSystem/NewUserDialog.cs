using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class NewUserDialog : Form
    {
        // Public getters
        public string Username => txtUsername.Text.Trim();
        public string? FullName => string.IsNullOrWhiteSpace(txtFullName.Text) ? null : txtFullName.Text.Trim();
        public string Password => txtPassword.Text;

        // Controls
        readonly TextBox txtUsername = new() { TabIndex = 0 };
        readonly TextBox txtFullName = new() { TabIndex = 1 };
        readonly TextBox txtPassword = new() { UseSystemPasswordChar = true, TabIndex = 2 };
        readonly CheckBox chkShowPass = new() { Text = "Hiện mật khẩu", AutoSize = true, TabIndex = 3 };
        readonly Button btnOK = new() { Text = "OK", AutoSize = true, TabIndex = 4 };
        readonly Button btnCancel = new() { Text = "Hủy", AutoSize = true, TabIndex = 5 };
        readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        public NewUserDialog()
        {
            // Form chrome
            Text = "Tạo tài khoản";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Width = 420; Height = 240;

            // Layout chính
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(12),
                AutoSize = true
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); // cột label
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // cột input
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Username
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // FullName
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Password + checkbox
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Buttons

            // Username
            var lblUser = new Label { Text = "&Username", AutoSize = true, Anchor = AnchorStyles.Left };
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.PlaceholderText = "ví dụ: dungvt";
            layout.Controls.Add(lblUser, 0, 0);
            layout.Controls.Add(txtUsername, 1, 0);

            // FullName
            var lblFull = new Label { Text = "Họ và tên (tuỳ chọn)", AutoSize = true, Anchor = AnchorStyles.Left };
            txtFullName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layout.Controls.Add(lblFull, 0, 1);
            layout.Controls.Add(txtFullName, 1, 1);

            // Password + checkbox hiển thị
            var lblPass = new Label { Text = "&Mật khẩu", AutoSize = true, Anchor = AnchorStyles.Left };
            var passPanel = new TableLayoutPanel
            {
                ColumnCount = 2,
                AutoSize = true,
                Dock = DockStyle.Fill
            };
            passPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            passPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            passPanel.Controls.Add(txtPassword, 0, 0);
            passPanel.Controls.Add(chkShowPass, 1, 0);

            layout.Controls.Add(lblPass, 0, 2);
            layout.Controls.Add(passPanel, 1, 2);

            // Buttons (canh phải)
            var btnPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Fill,
                AutoSize = true
            };
            btnCancel.DialogResult = DialogResult.Cancel;
            btnOK.DialogResult = DialogResult.OK;
            btnPanel.Controls.Add(btnCancel);
            btnPanel.Controls.Add(btnOK);

            layout.SetColumnSpan(btnPanel, 2);
            layout.Controls.Add(btnPanel, 0, 3);

            Controls.Add(layout);

            // Accept/Cancel
            AcceptButton = btnOK;
            CancelButton = btnCancel;

            // ErrorProvider
            ep.ContainerControl = this;

            // Events
            chkShowPass.CheckedChanged += (_, __) =>
                txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;

            btnOK.Click += (_, __) =>
            {
                if (!ValidateAll())
                {
                    DialogResult = DialogResult.None; // ở lại form
                    return;
                }
                Close();
            };

            btnCancel.Click += (_, __) => Close();

            // Gợi ý tooltips nhẹ
            var tip = new ToolTip { IsBalloon = false, ShowAlways = true };
            tip.SetToolTip(txtUsername, "Chỉ nên gồm chữ cái, số, dấu gạch dưới. Tối thiểu 3 ký tự.");
            tip.SetToolTip(txtPassword, "Tối thiểu 6 ký tự. Nên có chữ hoa, thường và số.");
        }

        bool ValidateAll()
        {
            bool ok = true;
            ep.SetError(txtUsername, "");
            ep.SetError(txtPassword, "");

            // Username: a-z, 0-9, underscore, >=3
            if (string.IsNullOrWhiteSpace(Username) ||
                !Regex.IsMatch(Username, @"^[a-zA-Z0-9_]{3,}$"))
            {
                ep.SetError(txtUsername, "Username không hợp lệ (>=3 ký tự, chỉ chữ/số/_).");
                ok = false;
            }

            // Password: >=6
            if (string.IsNullOrEmpty(Password) || Password.Length < 6)
            {
                ep.SetError(txtPassword, "Mật khẩu tối thiểu 6 ký tự.");
                ok = false;
            }

            return ok;
        }
    }

}
