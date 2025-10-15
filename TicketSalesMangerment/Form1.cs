using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using TicketSalesMangerment.Models; // Thêm namespace này để truy cập model

namespace TicketSalesMangerment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDn.Text) || string.IsNullOrWhiteSpace(txtMk.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var context = new TicketSalesMangerment.Models.TicketSalesContext())
            {
                string username = txtDn.Text.Trim();
                string password = txtMk.Text.Trim();

                Users user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ Lấy ra form cha (FormMain)
                    frmMain mainForm = this.Owner as frmMain;

                    // ✅ Tạo và hiển thị FormTicketSales trên FormMain
                    frmTicketSales frm = new frmTicketSales();
                    if (mainForm != null)
                        frm.Owner = mainForm; // Gán chủ sở hữu để form nằm trên FormMain

                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.Show();

                    // ✅ Đóng form đăng nhập
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu chưa chính xác!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void btnDangKi_Click(object sender, EventArgs e)
        {
            FormDangKi frm = new FormDangKi();
            frm.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
