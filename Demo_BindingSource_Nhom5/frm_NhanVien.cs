using Microsoft.EntityFrameworkCore;
namespace Demo_BindingSource_Nhom5
{
    public partial class frm_NhanVien : Form
    {
        private readonly BindingSource bs = new BindingSource();
        public frm_NhanVien()
        {
            InitializeComponent();
            CauHinhGiaoDien();

            bs.DataSource = new List<NhanVien>();
            dataGridView1.DataSource = bs;          // CHỈ GÁN MỘT LẦN
            bs.CurrentChanged += (s, e) => HienThi();

            Load += frm_NhanVien_Load;
            dataGridView1.CellClick += (s, e) => { if (e.RowIndex >= 0) HienThi(); };

            btnEnter.Click += (s, e) => ThucHien(TaiDanhSach);
            btnRefesh.Click += (s, e) => ThucHien(() =>
            {
                txtSearch.Clear();
                TaiDanhSach();
                XoaONhap();
            });
        }
        private void CauHinhGiaoDien()
        {
            btnXuatExcel.Visible = false;           // nút này không dùng trong demo

            cbmChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmChucVu.Items.AddRange(new object[] { "Quản lý", "Thu ngân", "Phục vụ", "Kỹ thuật" });

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            ThemCot("Id", "Mã NV");
            ThemCot("TenNhanVien", "Tên nhân viên");
            ThemCot("SDT", "Số điện thoại");
            ThemCot("ChucVu", "Chức vụ");
            ThemCot("DiaChi", "Địa chỉ");
            ThemCot("LuongCoBan", "Lương cơ bản", "N0");
        }

        private void ThemCot(string thuocTinh, string tieuDe, string dinhDang = "")
        {
            var cot = new DataGridViewTextBoxColumn
            {
                Name = thuocTinh,
                DataPropertyName = thuocTinh,
                HeaderText = tieuDe
            };
            cot.DefaultCellStyle.Format = dinhDang;
            dataGridView1.Columns.Add(cot);
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            ThucHien(() =>
            {
                using var db = new QLNVDbContext();
                db.Database.EnsureCreated();        // tự tạo CSDL nếu chưa có
                TaiDanhSach();
            });
        }
        // Tải và tìm kiếm: chỉ đổi nguồn của BindingSource
        private void TaiDanhSach()
        {
            string tuKhoa = txtSearch.Text.Trim();

            using var db = new QLNVDbContext();
            bs.DataSource = db.NhanViens
                .AsNoTracking()
                .Where(x => tuKhoa == "" || x.TenNhanVien.Contains(tuKhoa) || x.SDT.Contains(tuKhoa))
                .ToList();
        }

        // Đưa dòng đang chọn (bs.Current) lên các ô nhập
        private void HienThi()
        {
            if (bs.Current is not NhanVien nv)
            {
                XoaONhap();
                return;
            }

            txtTen.Text = nv.TenNhanVien;
            txtSDT.Text = nv.SDT;
            cbmChucVu.SelectedItem = nv.ChucVu;
            txtDiaChi.Text = nv.DiaChi;
            txtLuong.Text = nv.LuongCoBan.ToString("0");
        }

        private void XoaONhap()
        {
            txtTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtLuong.Clear();
            cbmChucVu.SelectedIndex = -1;
            txtTen.Focus();
        }

        private NhanVien? LayTuForm()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                cbmChucVu.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng nhập tên, số điện thoại và chọn chức vụ.");
                return null;
            }

            if (!decimal.TryParse(txtLuong.Text, out decimal luong) || luong < 0)
            {
                MessageBox.Show("Lương phải là số không âm.");
                return null;
            }

            return new NhanVien
            {
                TenNhanVien = txtTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                ChucVu = cbmChucVu.Text,
                DiaChi = txtDiaChi.Text.Trim(),
                LuongCoBan = luong
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var nv = LayTuForm();
            if (nv == null) return;

            ThucHien(() =>
            {
                using var db = new QLNVDbContext();
                db.NhanViens.Add(nv);
                db.SaveChanges();                   // 1. lưu CSDL (nv.Id được cấp)

                bs.Add(nv);                         // 2. bảng tự thêm dòng
                bs.Position = bs.Count - 1;
            });
        }

        private void btnAlter_Click(object sender, EventArgs e)
        {
            if (bs.Current is not NhanVien cu) return;
            var nv = LayTuForm();
            if (nv == null) return;
            nv.Id = cu.Id;

            ThucHien(() =>
            {
                using var db = new QLNVDbContext();
                db.NhanViens.Update(nv);
                db.SaveChanges();

                bs[bs.Position] = nv;               // bảng tự cập nhật dòng
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current is not NhanVien nv) return;

            var chon = MessageBox.Show($"Xóa nhân viên {nv.TenNhanVien}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (chon != DialogResult.Yes) return;

            ThucHien(() =>
            {
                using var db = new QLNVDbContext();
                db.NhanViens.Remove(nv);
                db.SaveChanges();

                bs.RemoveCurrent();                 // bảng tự bỏ dòng
            });
        }
        // Gom xử lý lỗi CSDL vào một chỗ
        private static void ThucHien(Action viec)
        {
            try
            {
                viec();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
