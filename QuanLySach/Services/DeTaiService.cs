using System;
using System.Collections.Generic;
using QuanLyDeTai.Models;
using QuanLyDeTai.Repositories;

namespace QuanLyDeTai.Services
{
    public class DeTaiService
    {
        private readonly DeTaiRepository repository = new DeTaiRepository();

        public List<DeTai> LayDanhSach()
        {
            return repository.LayDanhSach();
        }

        public List<DeTai> TimKiem(string tuKhoa)
        {
            return repository.TimKiem(tuKhoa);
        }

        public void Them(DeTai dt)
        {
            KiemTra(dt);
            repository.Them(dt);
        }

        public void Sua(DeTai dt)
        {
            KiemTra(dt);
            repository.Sua(dt);
        }

        public void Xoa(string maDT)
        {
            if (string.IsNullOrWhiteSpace(maDT))
                throw new ArgumentException("Vui lòng chọn đề tài cần xóa.");

            repository.Xoa(maDT);
        }

        private void KiemTra(DeTai dt)
        {
            if (dt == null)
                throw new ArgumentException("Dữ liệu đề tài không hợp lệ.");

            if (string.IsNullOrWhiteSpace(dt.TenDT))
                throw new ArgumentException("Tên đề tài không được để trống.");

            if (string.IsNullOrWhiteSpace(dt.LinhVuc))
                throw new ArgumentException("Lĩnh vực không được để trống.");

            if (string.IsNullOrWhiteSpace(dt.CapDeTai))
                throw new ArgumentException("Cấp đề tài không được để trống.");

            if (dt.NamThucHien <= 0)
                throw new ArgumentException("Năm thực hiện không hợp lệ.");
        }
    }
}