using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class ResetPasswordDialog : Form
    {
        // Lấy mật khẩu mới sau khi DialogResult == OK
        public string NewPassword => txtNewPassword.Text;

        private readonly TextBox txtNewPassword = new() { UseSystemPasswordChar = true, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        private readonly TextBox txtConfirm = new() { UseSystemPasswordChar = true, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        private readonly CheckBox chkShow = new() { Text = "Hiện mật khẩu" };
        private readonly Button btnOK = new() { Text = "OK", DialogResult = DialogResult.None, AutoSize = true };
        private readonly Button btnCancel = new() { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        private readonly Label lblMsg = new() { ForeColor = Color.Firebrick, AutoSize = true };

        public ResetPasswordDialog()
        {
            Text = "Đặt lại mật khẩu";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false; MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Width = 420; Height = 230;

            // Bố cục: TableLayoutPanel
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(12),
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // Hàng 1: Nhãn + Mật khẩu mới
            table.Controls.Add(new Label { Text = "Mật khẩu mới", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 6, 8, 0) }, 0, 0);
            table.Controls.Add(txtNewPassword, 1, 0);

            // Hàng 2: Nhãn + Xác nhận
            table.Controls.Add(new Label { Text = "Xác nhận", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 6, 8, 0) }, 0, 1);
            table.Controls.Add(txtConfirm, 1, 1);

            // Hàng 3: checkbox hiện mật khẩu
            table.Controls.Add(new Label { Text = "", AutoSize = true }, 0, 2);
            table.Controls.Add(chkShow, 1, 2);

            // Hàng 4: thông báo lỗi
            table.Controls.Add(new Label { Text = "", AutoSize = true }, 0, 3);
            table.Controls.Add(lblMsg, 1, 3);

            // Hàng 5: nút
            var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            flow.Controls.Add(btnOK);
            flow.Controls.Add(btnCancel);
            table.Controls.Add(new Label { Text = "", AutoSize = true }, 0, 4);
            table.Controls.Add(flow, 1, 4);

            Controls.Add(table);

            // Phím tắt
            AcceptButton = btnOK;
            CancelButton = btnCancel;

            // Sự kiện
            chkShow.CheckedChanged += (_, __) =>
            {
                var visible = chkShow.Checked ? false : true;
                txtNewPassword.UseSystemPasswordChar = visible;
                txtConfirm.UseSystemPasswordChar = visible;
            };

            btnOK.Click += (_, __) =>
            {
                lblMsg.Text = "";

                var pwd = txtNewPassword.Text;
                var cf = txtConfirm.Text;

                if (string.IsNullOrWhiteSpace(pwd))
                {
                    lblMsg.Text = "Vui lòng nhập mật khẩu mới.";
                    txtNewPassword.Focus();
                    return;
                }
                if (pwd.Length < 8)
                {
                    lblMsg.Text = "Mật khẩu tối thiểu 8 ký tự.";
                    txtNewPassword.Focus();
                    return;
                }
                if (pwd != cf)
                {
                    lblMsg.Text = "Mật khẩu xác nhận không khớp.";
                    txtConfirm.Focus();
                    return;
                }

                // OK
                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel.Click += (_, __) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
        }
    }

}
