using System;
using System.Linq;
using System.Windows.Forms;
using TicketSalesMangerment.Models; // ← namespace thật của anh

namespace TicketSalesMangerment
{
    public partial class FormDangKi : Form
    {
        public FormDangKi()
        {
            InitializeComponent();
        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            string username = txtMa.Text.Trim();
            string password = txtMatKhau.Text.Trim();
            string confirmPassword = txtXacNhanMatKhau.Text.Trim();

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            using (var db = new TicketSalesContext()) // 'User' là DbContext trong Models
            {
                // Kiểm tra tài khoản đã tồn tại chưa
                var existingUser = db.Users.FirstOrDefault(u => u.Username == username);
                if (existingUser != null)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!");
                    return;
                }

                // Tạo tài khoản mới
                var newUser = new Users
                {
                    Username = username,
                    Password = password
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }

            MessageBox.Show("Đăng ký thành công tài khoản.");
        }

    }
}
