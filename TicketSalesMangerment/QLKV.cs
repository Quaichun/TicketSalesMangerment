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
    public partial class QLKV : Form
    {
        private List<string> _existingAreas;
        public string NewAreaName;

        public QLKV(List<string> existingAreas)
        {
            InitializeComponent();
            _existingAreas = existingAreas ?? new List<string>();
            NewAreaName = null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            string ten = txtTen.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã số và tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_existingAreas.Any(x => string.Equals(x, ten, StringComparison.CurrentCultureIgnoreCase)))
            {
                MessageBox.Show("Tên khu vực đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NewAreaName = ten;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtMa_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMa_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
