using System;
using System.Linq;
using System.Windows.Forms;

namespace DE1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadGiaoDich(chiLayGuiTien: false);
            ResetForm();
        }

        private void LoadComboBoxes()
        {
            using var db = new QLTKContext();
            var accounts = db.TaiKhoans.OrderBy(t => t.STK).ToList();

            cboSoTK.DataSource = accounts;
            cboSoTK.DisplayMember = "STK";
            cboSoTK.ValueMember = "STK";
            cboSoTK.DropDownStyle = ComboBoxStyle.DropDownList;
            if (accounts.Count > 0)
                cboSoTK.SelectedIndex = 0;

            cboLoaiGD.Items.Clear();
            cboLoaiGD.Items.Add("Nhận tiền");
            cboLoaiGD.Items.Add("Rút tiền");
            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.SelectedIndex = 0;
        }

        private void LoadGiaoDich(bool chiLayGuiTien)
        {
            using var db = new QLTKContext();
            var query = db.GiaoDiches.AsQueryable();

            if (chiLayGuiTien)
                query = query.Where(g => g.SoTien > 0);

            var data = query
                .OrderBy(g => g.Id)
                .Select(g => new
                {
                    ID = g.Id,
                    LoaiGD = g.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
                    SoTien = Math.Abs(g.SoTien),
                    NoiDung = g.NoiDung ?? string.Empty,
                    STK = g.STK
                })
                .ToList();

            dgvGiaoDich.DataSource = data;
            if (dgvGiaoDich.Columns["STK"] != null)
                dgvGiaoDich.Columns["STK"].Visible = false;
        }

        private void ResetForm()
        {
            if (cboSoTK.Items.Count > 0)
                cboSoTK.SelectedIndex = 0;
            if (cboLoaiGD.Items.Count > 0)
                cboLoaiGD.SelectedIndex = 0;

            txtSoTien.Clear();
            txtNoiDung.Clear();
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvGiaoDich.Rows[e.RowIndex];
            cboSoTK.SelectedValue = row.Cells["STK"].Value?.ToString();
            cboLoaiGD.SelectedItem = row.Cells["LoaiGD"].Value?.ToString();
            txtSoTien.Text = row.Cells["SoTien"].Value?.ToString();
            txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString();
        }

        private void bthThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoTien.Text.Trim(), out int soTienNhap) ||
                soTienNhap < 1 || soTienNhap > 100_000_000)
            {
                MessageBox.Show("Vui lòng nhập số tiền từ 1-100000000!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string stk = cboSoTK.SelectedValue?.ToString() ?? string.Empty;
            string loaiGD = cboLoaiGD.SelectedItem?.ToString() ?? "Nhận tiền";
            bool isRutTien = loaiGD == "Rút tiền";

            using var db = new QLTKContext();

            if (isRutTien)
            {
                var tk = db.TaiKhoans.FirstOrDefault(t => t.STK == stk);
                if (tk == null) return;

                int tongGiaoDich = db.GiaoDiches
                    .Where(g => g.STK == stk)
                    .Sum(g => (int?)g.SoTien) ?? 0;

                decimal soDuCuoiKy = tk.SoDuDauKy + tongGiaoDich;

                if (soTienNhap > soDuCuoiKy)
                {
                    MessageBox.Show("Tài khoản không đủ số tiền để rút!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var gd = new GiaoDich
            {
                STK = stk,
                SoTien = isRutTien ? -soTienNhap : soTienNhap,
                NoiDung = string.IsNullOrWhiteSpace(txtNoiDung.Text) ? null : txtNoiDung.Text.Trim()
            };

            db.GiaoDiches.Add(gd);
            db.SaveChanges();

            MessageBox.Show("Thêm mới giao dịch thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadGiaoDich(chiLayGuiTien: false);
            ResetForm();
        }

        private void mnuGuiTien_Click(object sender, EventArgs e)
        {
            LoadGiaoDich(chiLayGuiTien: true);
        }

        private void mnuSoDuCuoiKy_Click(object sender, EventArgs e)
        {
            using var db = new QLTKContext();

            var danhSach = db.TaiKhoans
                .OrderBy(t => t.STK)
                .Select(t => new
                {
                    t.STK,
                    SoDuCuoiKy = t.SoDuDauKy + db.GiaoDiches
                        .Where(g => g.STK == t.STK)
                        .Sum(g => (decimal?)g.SoTien) ?? 0m
                })
                .ToList();

            var lines = danhSach.Select((item, index) =>
                $"{index + 1}. TK {item.STK} - SDCK: {item.SoDuCuoiKy:0.##}");

            string thongBao = "Số dư cuối kỳ:\n" + string.Join("\n", lines);

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}