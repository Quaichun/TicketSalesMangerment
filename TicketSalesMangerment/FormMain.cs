using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicketSalesMangerment
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu sender là mnuTicketSales thì mở giao diện Quản lý bán vé
            if (sender == mnuTicketSales)
            {
                // Kiểm tra nếu form đã mở thì không mở lại
                foreach (Form child in this.MdiChildren)
                {
                    if (child is frmTicketSales)
                    {
                        child.Activate();
                        return;
                    }
                }


                frmTicketSales frm = new frmTicketSales();
                frm.MdiParent = this;
                //center the child form within the parent form
                frm.StartPosition = FormStartPosition.CenterScreen;
             
                frm.Show();
            }
            // Có thể xử lý các chức năng khác ở đây nếu cần
        }

        private void chứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuLogin_Click(object sender, EventArgs e)
        {
            // Mở form đăng nhập (Form1) dạng dialog và gán Owner là frmMain
            using (var loginForm = new Form1())
            {
                loginForm.Owner = this; // ✅ Gán chủ sở hữu để form đăng nhập hiển thị trên frmMain
                loginForm.StartPosition = FormStartPosition.CenterParent;

                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // ✅ Kiểm tra nếu form bán vé đã mở thì chỉ kích hoạt
                    foreach (Form child in this.MdiChildren)
                    {
                        if (child is frmTicketSales)
                        {
                            child.Activate();
                            return;
                        }
                    }

                    // ✅ Mở form bán vé bên trong frmMain (MDI)
                    frmTicketSales frm = new frmTicketSales();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
            }
        }


        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
