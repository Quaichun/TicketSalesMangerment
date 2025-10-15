using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TicketSalesMangerment.Models;

namespace TicketSalesMangerment
{
    public partial class frmTicketSales : Form
    {
        private TicketSalesContext db = new TicketSalesContext();

        public frmTicketSales()
        {
            InitializeComponent();
        }

        private void frmTicketSales_Load(object sender, EventArgs e)
        {
            // Nạp danh sách khu vực vào ComboBox
            cboArea.Items.Clear();
            var areas = db.KhuVucs.ToList();
            foreach (var kv in areas)
            {
                cboArea.Items.Add(kv.AreaName);
            }
        }

        private int GetSeatPrice(int seatNumber)
        {
            if (seatNumber >= 1 && seatNumber <= 5) return 100000;
            if (seatNumber >= 6 && seatNumber <= 10) return 110000;
            if (seatNumber >= 11 && seatNumber <= 15) return 120000;
            if (seatNumber >= 16 && seatNumber <= 20) return 130000;
            return 0;
        }

        private void HandleSeatButtonClick(Button btn, int seatNumber)
        {
            if (btn.BackColor == Color.Gold)
                return; // Ghế đã mua, không cho chọn lại

            if (btn.BackColor == Color.Lime)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }
            else
            {
                btn.BackColor = Color.Lime;
                btn.ForeColor = Color.Black;
            }

            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            int total = 0;
            for (int i = 1; i <= 20; i++)
            {
                var btn = this.Controls.Find($"btn{i}", true).FirstOrDefault() as Button;
                if (btn != null && btn.BackColor == Color.Lime)
                {
                    total += GetSeatPrice(i);
                }
            }
            txtTotalPrice.Text = total.ToString("N0");
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            // Lấy thông tin người mua
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            bool gender = radMale.Checked ? true : false;
            string areaName = cboArea.SelectedItem != null ? cboArea.SelectedItem.ToString() : "";

            // Lấy danh sách ghế được chọn
            List<int> selectedSeats = new List<int>();
            int total = 0;

            for (int i = 1; i <= 20; i++)
            {
                var btn = this.Controls.Find($"btn{i}", true).FirstOrDefault() as Button;
                if (btn != null && btn.BackColor == Color.Lime)
                {
                    selectedSeats.Add(i);
                    total += GetSeatPrice(i);
                }
            }

            // Kiểm tra nhập thiếu
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(areaName) || selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn ghế!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra khu vực, nếu chưa có thì thêm mới
            var area = db.KhuVucs.FirstOrDefault(k => k.AreaName == areaName);
            if (area == null)
            {
                area = new KhuVuc
                {
                    AreaID = db.KhuVucs.Any() ? db.KhuVucs.Max(k => k.AreaID) + 1 : 1,
                    AreaName = areaName
                };
                db.KhuVucs.Add(area);
                db.SaveChanges();
            }

            // Kiểm tra khách hàng, nếu chưa có thì thêm mới
            var customer = db.KhachHangs.FirstOrDefault(k => k.SDT == phone);
            if (customer == null)
            {
                customer = new KhachHang
                {
                    TenKH = name,
                    SDT = phone,
                    GioiTinh = gender,
                    MaKV = area.AreaID
                };
                db.KhachHangs.Add(customer);
                db.SaveChanges();
            }

            // Tạo hóa đơn
            var invoice = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = total,
                MaKH = customer.MaKH
            };
            db.HoaDons.Add(invoice);
            db.SaveChanges();

            // Thêm chi tiết hóa đơn
            foreach (int seat in selectedSeats)
            {
                var detail = new TicketSalesMangerment.Models.ChiTietHoaDon
                {
                    MaHD = invoice.MaHD,
                    SoGhe = seat,
                    DonGia = GetSeatPrice(seat),
                    ThanhTien = GetSeatPrice(seat)
                };
                db.ChiTiets.Add(detail);
            }


            db.SaveChanges();

            // Hiển thị ra DataGridView
            string seatList = string.Join(", ", selectedSeats);
            dgvBill.Rows.Add(name, phone, total.ToString("N0"), $"{areaName}: {seatList}");

            // Đổi màu ghế sang vàng
            foreach (int seat in selectedSeats)
            {
                var btn = this.Controls.Find($"btn{seat}", true).FirstOrDefault() as Button;
                if (btn != null)
                {
                    btn.BackColor = Color.Gold;
                    btn.ForeColor = Color.Black;
                }
            }

            MessageBox.Show($"Đặt vé thành công!\nKhách hàng: {name}\nGhế: {seatList}\nTổng tiền: {total:N0} VNĐ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset form
            txtName.Text = "";
            txtPhone.Text = "";
            radMale.Checked = radFemale.Checked = false;
            cboArea.SelectedIndex = -1;
            txtTotalPrice.Text = "0";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvBill.CurrentRow != null)
            {
                dgvBill.Rows.Remove(dgvBill.CurrentRow);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Lấy danh sách khu vực hiện tại trong ComboBox
            List<string> existingAreas = new List<string>();
            foreach (var item in cboArea.Items)
            {
                existingAreas.Add(item.ToString());
            }

            // Mở form QLKV và truyền danh sách khu vực hiện có
            using (var f = new QLKV(existingAreas))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    using (var db = new TicketSalesContext())
                    {
                        cboArea.Items.Clear();
                        foreach (var kv in db.KhuVucs.ToList())
                        {
                            cboArea.Items.Add(kv.AreaName);
                        }

                        if (!string.IsNullOrEmpty(f.NewAreaName))
                        {
                            cboArea.SelectedItem = f.NewAreaName;
                        }
                    }
                }
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Gán sự kiện click cho tất cả các ghế
        private void btn1_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn1, 1);
        private void btn2_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn2, 2);
        private void btn3_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn3, 3);
        private void btn4_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn4, 4);
        private void btn5_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn5, 5);
        private void btn6_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn6, 6);
        private void btn7_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn7, 7);
        private void btn8_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn8, 8);
        private void btn9_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn9, 9);
        private void btn10_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn10, 10);
        private void btn11_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn11, 11);
        private void btn12_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn12, 12);
        private void btn13_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn13, 13);
        private void btn14_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn14, 14);
        private void btn15_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn15, 15);
        private void btn16_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn16, 16);
        private void btn17_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn17, 17);
        private void btn18_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn18, 18);
        private void btn19_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn19, 19);
        private void btn20_Click(object sender, EventArgs e) => HandleSeatButtonClick(btn20, 20);
    }
}
