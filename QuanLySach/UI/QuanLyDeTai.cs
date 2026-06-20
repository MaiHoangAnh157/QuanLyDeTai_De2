using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyDeTai.Models;
using QuanLyDeTai.Services;

namespace QuanLyDeTai.UI
{
    public partial class frmQuanLyDeTai : Form
    { 
        private readonly DeTaiService deTaiService = new DeTaiService();
        private readonly GiangVienService giangVienService = new GiangVienService();
        private readonly ThamGiaService thamGiaService = new ThamGiaService();
        private readonly ThongKeService thongKeService = new ThongKeService();

        public frmQuanLyDeTai()
        {
            InitializeComponent();

            GanSuKien();
            KhoiTaoBanDau();
            LoadTatCa();
        }


        private void frmQuanLyDeTai_Shown(object sender, EventArgs e)
        {
            LoadTatCa();
        }

        private void GanSuKien()
        {
            btnThemDT.Click -= btnThemDT_Click;
            btnSuaDT.Click -= btnSuaDT_Click;
            btnXoaDT.Click -= btnXoaDT_Click;

            btnThemGV.Click -= btnThemGV_Click;
            btnSuaGV.Click -= btnSuaGV_Click;
            btnXoaGV.Click -= btnXoaGV_Click;

            btnThemTG.Click -= btnThemTG_Click;
            btnSuaTG.Click -= btnSuaTG_Click;
            btnXoaTG.Click -= btnXoaTG_Click;

            btnTimKiem.Click -= btnTimKiem_Click;
            btnHienThi.Click -= btnHienThi_Click;
            btnThongKeGioTheoNam.Click -= btnThongKeGioTheoNam_Click;
            btnNamNhieuGioNhat.Click -= btnNamNhieuGioNhat_Click;
            btnLamMoi.Click -= btnLamMoi_Click;

   
            dgvKetQua.CellClick -= dgvKetQua_CellClick;

            btnThemDT.Click += btnThemDT_Click;
            btnSuaDT.Click += btnSuaDT_Click;
            btnXoaDT.Click += btnXoaDT_Click;

            btnThemGV.Click += btnThemGV_Click;
            btnSuaGV.Click += btnSuaGV_Click;
            btnXoaGV.Click += btnXoaGV_Click;

            btnThemTG.Click += btnThemTG_Click;
            btnSuaTG.Click += btnSuaTG_Click;
            btnXoaTG.Click += btnXoaTG_Click;

            btnTimKiem.Click += btnTimKiem_Click;
            btnHienThi.Click += btnHienThi_Click;
            btnThongKeGioTheoNam.Click += btnThongKeGioTheoNam_Click;
            btnNamNhieuGioNhat.Click += btnNamNhieuGioNhat_Click;
            btnLamMoi.Click += btnLamMoi_Click;

       
            dgvKetQua.CellClick += dgvKetQua_CellClick;
        }

        private void frmQuanLyDeTai_Load(object sender, EventArgs e)
        {
           
        }

        private void KhoiTaoBanDau()
        {
            cboCapDeTai.Items.Clear();
            cboCapDeTai.Items.Add("Cấp khoa");
            cboCapDeTai.Items.Add("Cấp trường");
            cboCapDeTai.Items.Add("Cấp bộ");
            cboCapDeTai.DropDownStyle = ComboBoxStyle.DropDownList;

            nudNamThucHien.Minimum = 2000;
            nudNamThucHien.Maximum = 2100;
            nudNamThucHien.Value = DateTime.Now.Year;

            nudNamThamGia.Minimum = 2000;
            nudNamThamGia.Maximum = 2100;
            nudNamThamGia.Value = DateTime.Now.Year;

            nudNamThongKe.Minimum = 2000;
            nudNamThongKe.Maximum = 2100;
            nudNamThongKe.Value = DateTime.Now.Year;

            nudSoGioThamGia.Minimum = 0;
            nudSoGioThamGia.Maximum = 10000;

        }

        private void LoadTatCa()
        {
            LoadComboBox();

            HienThiDeTai(deTaiService.LayDanhSach());
            HienThiGiangVien(giangVienService.LayDanhSach());
            HienThiThamGia(thamGiaService.LayDanhSach());
        }
        private DeTai LayDeTaiTuForm()
        {
            return new DeTai
            {
                MaDT = txtMaDT.Text.Trim(),
                TenDT = txtTenDT.Text.Trim(),
                LinhVuc = txtLinhVuc.Text.Trim(),
                CapDeTai = cboCapDeTai.Text.Trim(),
                NamThucHien = (int)nudNamThucHien.Value
            };
        }

        private void LoadComboBox()
        {
            List<GiangVien> danhSachGV = giangVienService.LayDanhSach();
            List<DeTai> danhSachDT = deTaiService.LayDanhSach();

            cboGiangVien.DataSource = null;
            cboGiangVien.DataSource = danhSachGV.ToList();
            cboGiangVien.DisplayMember = "HoTen";
            cboGiangVien.SelectedIndex = -1;

            cboGVHienThi.DataSource = null;
            cboGVHienThi.DataSource = danhSachGV.ToList();
            cboGVHienThi.DisplayMember = "HoTen";
            cboGVHienThi.SelectedIndex = -1;

            cboGVThongKe.DataSource = null;
            cboGVThongKe.DataSource = danhSachGV.ToList();
            cboGVThongKe.DisplayMember = "HoTen";
            cboGVThongKe.SelectedIndex = -1;

            cboGVNamNhieuGio.DataSource = null;
            cboGVNamNhieuGio.DataSource = danhSachGV.ToList();
            cboGVNamNhieuGio.DisplayMember = "HoTen";
            cboGVNamNhieuGio.SelectedIndex = -1;

            cboDeTai.DataSource = null;
            cboDeTai.DataSource = danhSachDT.ToList();
            cboDeTai.DisplayMember = "TenDT";
            cboDeTai.SelectedIndex = -1;
        }

        private void CauHinhDgv(DataGridView dgv)
        {
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void HienThiDeTai(List<DeTai> danhSach)
        {
            CauHinhDgv(dgvDeTai);

            dgvDeTai.Columns.Add("MaDT", "Mã ĐT");
            dgvDeTai.Columns.Add("TenDT", "Tên đề tài");
            dgvDeTai.Columns.Add("LinhVuc", "Lĩnh vực");
            dgvDeTai.Columns.Add("CapDeTai", "Cấp đề tài");
            dgvDeTai.Columns.Add("NamThucHien", "Năm thực hiện");

            foreach (DeTai dt in danhSach)
            {
                dgvDeTai.Rows.Add(
                    dt.MaDT,
                    dt.TenDT,
                    dt.LinhVuc,
                    dt.CapDeTai,
                    dt.NamThucHien
                );
            }
        }
        private void HienThiGiangVien(List<GiangVien> danhSach)
        {
            CauHinhDgv(dataGridView2);

            dataGridView2.Columns.Add("MaGV", "Mã GV");
            dataGridView2.Columns.Add("HoTen", "Họ tên");
            dataGridView2.Columns.Add("SDT", "SĐT");
            dataGridView2.Columns.Add("Khoa", "Khoa");
            dataGridView2.Columns.Add("Email", "Email");

            foreach (GiangVien gv in danhSach)
            {
                dataGridView2.Rows.Add(
                    gv.MaGV,
                    gv.HoTen,
                    gv.SDT,
                    gv.Khoa,
                    gv.Email
                );
            }
        }

        private void HienThiThamGia(List<ThamGiaDeTai> danhSach)
        {
            CauHinhDgv(dataGridView3);

            dataGridView3.Columns.Add("MaTG", "Mã tham gia");
            dataGridView3.Columns.Add("MaGV", "Mã giảng viên");
            dataGridView3.Columns.Add("HoTen", "Họ tên");
            dataGridView3.Columns.Add("MaDT", "Mã đề tài");
            dataGridView3.Columns.Add("TenDT", "Tên đề tài");
            dataGridView3.Columns.Add("NamThamGia", "Năm tham gia");
            dataGridView3.Columns.Add("SoGioThamGia", "Số giờ tham gia");

            foreach (ThamGiaDeTai tg in danhSach)
            {
                dataGridView3.Rows.Add(
                    tg.MaTG,
                    tg.MaGV,
                    tg.GiangVien == null ? "" : tg.GiangVien.HoTen,
                    tg.MaDT,
                    tg.DeTai == null ? "" : tg.DeTai.TenDT,
                    tg.NamThamGia,
                    tg.SoGioThamGia
                );
            }
        }

        private void HienThiThongKe(List<ThongKeGio> danhSach)
        {
            CauHinhDgv(dgvKetQua);

            dgvKetQua.Columns.Add("MaGV", "Mã GV");
            dgvKetQua.Columns.Add("HoTen", "Họ tên");
            dgvKetQua.Columns.Add("Nam", "Năm");
            dgvKetQua.Columns.Add("TongSoGio", "Tổng số giờ");

            foreach (ThongKeGio tk in danhSach)
            {
                dgvKetQua.Rows.Add(
                    tk.MaGV,
                    tk.HoTen,
                    tk.Nam,
                    tk.TongSoGio
                );
            }
        }


        private GiangVien LayGiangVienTuForm()
        {
            return new GiangVien
            {
                MaGV = txtMaGV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                Khoa = txtKhoa.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };
        }

        private ThamGiaDeTai LayThamGiaTuForm()
        {
            GiangVien gv = cboGiangVien.SelectedItem as GiangVien;
            DeTai dt = cboDeTai.SelectedItem as DeTai;

            return new ThamGiaDeTai
            {
                MaTG = txtMaTG.Text.Trim(),
                MaGV = gv?.MaGV,
                MaDT = dt?.MaDT,
                NamThamGia = (int)nudNamThamGia.Value,
                SoGioThamGia = (int)nudSoGioThamGia.Value
            };
        }

        private void btnThemDT_Click(object sender, EventArgs e)
        {
            try
            {
                DeTai dt = LayDeTaiTuForm();
                deTaiService.Them(dt);

                MessageBox.Show("Thêm đề tài thành công.");
                LoadTatCa();
                LamMoiDeTai();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSuaDT_Click(object sender, EventArgs e)
        {
            try
            {
                DeTai dt = LayDeTaiTuForm();
                deTaiService.Sua(dt);

                MessageBox.Show("Sửa đề tài thành công.");
                LoadTatCa();
                LamMoiDeTai();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnThemGV_Click(object sender, EventArgs e)
        {
            try
            {
                GiangVien gv = LayGiangVienTuForm();
                giangVienService.Them(gv);

                MessageBox.Show("Thêm giảng viên thành công.");
                LoadTatCa();
                LamMoiGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSuaGV_Click(object sender, EventArgs e)
        {
            try
            {
                GiangVien gv = LayGiangVienTuForm();
                giangVienService.Sua(gv);

                MessageBox.Show("Sửa giảng viên thành công.");
                LoadTatCa();
                LamMoiGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoaGV_Click(object sender, EventArgs e)
        {
            try
            {
                giangVienService.Xoa(txtMaGV.Text.Trim());

                MessageBox.Show("Xóa giảng viên thành công.");
                LoadTatCa();
                LamMoiGiangVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnXoaDT_Click(object sender, EventArgs e)
        {
            try
            {
                deTaiService.Xoa(txtMaDT.Text.Trim());

                MessageBox.Show("Xóa đề tài thành công.");
                LoadTatCa();
                LamMoiDeTai();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnThemTG_Click(object sender, EventArgs e)
        {
            try
            {
                ThamGiaDeTai tg = LayThamGiaTuForm();
                thamGiaService.Them(tg);

                MessageBox.Show("Thêm tham gia đề tài thành công.");
                LoadTatCa();
                LamMoiThamGia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSuaTG_Click(object sender, EventArgs e)
        {
            try
            {
                ThamGiaDeTai tg = LayThamGiaTuForm();
                thamGiaService.Sua(tg);

                MessageBox.Show("Sửa tham gia đề tài thành công.");
                LoadTatCa();
                LamMoiThamGia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoaTG_Click(object sender, EventArgs e)
        {
            try
            {
                thamGiaService.Xoa(txtMaTG.Text.Trim());

                MessageBox.Show("Xóa tham gia đề tài thành công.");
                LoadTatCa();
                LamMoiThamGia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                HienThiDeTai(deTaiService.TimKiem(tuKhoa));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            try
            {
                GiangVien gv = cboGVHienThi.SelectedItem as GiangVien;
                string maGV = gv?.MaGV;

                HienThiThamGia(thamGiaService.LayDeTaiTheoGiangVien(maGV));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnThongKeGioTheoNam_Click(object sender, EventArgs e)
        {
            try
            {
                GiangVien gv = cboGVThongKe.SelectedItem as GiangVien;
                string maGV = gv?.MaGV;
                int nam = (int)nudNamThongKe.Value;

                HienThiThongKe(thongKeService.ThongKeTheoNam(maGV, nam));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNamNhieuGioNhat_Click(object sender, EventArgs e)
        {
            try
            {
                GiangVien gv = cboGVNamNhieuGio.SelectedItem as GiangVien;
                string maGV = gv?.MaGV;

                HienThiThongKe(thongKeService.TimNamNhieuGioNhat(maGV));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvKetQua.Rows[e.RowIndex];

            if (CoCot("MaDT") && CoCot("TenDT"))
            {
                txtMaDT.Text = row.Cells["MaDT"].Value?.ToString();
                txtTenDT.Text = row.Cells["TenDT"].Value?.ToString();
                txtLinhVuc.Text = row.Cells["LinhVuc"].Value?.ToString();
                cboCapDeTai.Text = row.Cells["CapDeTai"].Value?.ToString();

                if (row.Cells["NamThucHien"].Value != null)
                    nudNamThucHien.Value = Convert.ToDecimal(row.Cells["NamThucHien"].Value);
            }

            if (CoCot("MaGV") && CoCot("HoTen") && CoCot("SDT"))
            {
                txtMaGV.Text = row.Cells["MaGV"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
                txtKhoa.Text = row.Cells["Khoa"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }

            if (CoCot("MaTG"))
            {
                txtMaTG.Text = row.Cells["MaTG"].Value?.ToString();

                string maGV = row.Cells["MaGV"].Value?.ToString();
                string maDT = row.Cells["MaDT"].Value?.ToString();

                ChonGiangVienTheoMa(maGV);
                ChonDeTaiTheoMa(maDT);

                if (row.Cells["NamThamGia"].Value != null)
                    nudNamThamGia.Value = Convert.ToDecimal(row.Cells["NamThamGia"].Value);

                if (row.Cells["SoGioThamGia"].Value != null)
                    nudSoGioThamGia.Value = Convert.ToDecimal(row.Cells["SoGioThamGia"].Value);
            }
        }

        private bool CoCot(string tenCot)
        {
            return dgvKetQua.Columns.Contains(tenCot);
        }

        private void ChonGiangVienTheoMa(string maGV)
        {
            foreach (object item in cboGiangVien.Items)
            {
                GiangVien gv = item as GiangVien;

                if (gv?.MaGV == maGV)
                {
                    cboGiangVien.SelectedItem = item;
                    break;
                }
            }
        }

        private void ChonDeTaiTheoMa(string maDT)
        {
            foreach (object item in cboDeTai.Items)
            {
                DeTai dt = item as DeTai;

                if (dt?.MaDT == maDT)
                {
                    cboDeTai.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Làm mới ô nhập đề tài
                txtMaDT.Clear();
                txtTenDT.Clear();
                txtLinhVuc.Clear();
                cboCapDeTai.SelectedIndex = -1;
                nudNamThucHien.Value = DateTime.Now.Year;

                // 2. Làm mới ô nhập giảng viên
                txtMaGV.Clear();
                txtHoTen.Clear();
                txtSDT.Clear();
                txtKhoa.Clear();
                txtEmail.Clear();

                // 3. Làm mới ô nhập tham gia đề tài
                txtMaTG.Clear();
                cboGiangVien.SelectedIndex = -1;
                cboDeTai.SelectedIndex = -1;
                nudNamThamGia.Value = DateTime.Now.Year;
                nudSoGioThamGia.Value = 0;

                // 4. Làm mới phần tìm kiếm - thống kê
                txtTimKiem.Clear();

                cboGVHienThi.SelectedIndex = -1;
                cboGVThongKe.SelectedIndex = -1;
                cboGVNamNhieuGio.SelectedIndex = -1;

                nudNamThongKe.Value = DateTime.Now.Year;

                // 5. Xóa dữ liệu trong DataGridView tìm kiếm - thống kê
                CauHinhDgv(dgvKetQua);

                // 6. Load lại 3 danh sách chính
                LoadTatCa();

                MessageBox.Show("Làm mới dữ liệu thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LamMoiDeTai()
        {
            txtMaDT.Clear();
            txtTenDT.Clear();
            txtLinhVuc.Clear();
            cboCapDeTai.SelectedIndex = -1;
            nudNamThucHien.Value = DateTime.Now.Year;
        }

        private void LamMoiGiangVien()
        {
            txtMaGV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtKhoa.Clear();
            txtEmail.Clear();
        }

        private void LamMoiThamGia()
        {
            txtMaTG.Clear();
            cboGiangVien.SelectedIndex = -1;
            cboDeTai.SelectedIndex = -1;
            nudNamThamGia.Value = DateTime.Now.Year;
            nudSoGioThamGia.Value = 0;
        }
        private void label7_Click(object sender, EventArgs e)
        {
            
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void QuanLySach_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cboGVThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {

        }
    }
}
