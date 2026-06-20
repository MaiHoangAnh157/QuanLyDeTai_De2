using System;
using System.Collections.Generic;
using QuanLyDeTai.Models;
using QuanLyDeTai.Repositories;

namespace QuanLyDeTai.Services
{
    public class GiangVienService
    {
        private readonly GiangVienRepository repository = new GiangVienRepository();

        public List<GiangVien> LayDanhSach()
        {
            return repository.LayDanhSach();
        }

        public void Them(GiangVien gv)
        {
            KiemTra(gv);
            repository.Them(gv);
        }

        public void Sua(GiangVien gv)
        {
            KiemTra(gv);
            repository.Sua(gv);
        }

        public void Xoa(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                throw new ArgumentException("Vui lòng chọn giảng viên cần xóa.");

            repository.Xoa(maGV);
        }

        private void KiemTra(GiangVien gv)
        {
            if (gv == null)
                throw new ArgumentException("Dữ liệu giảng viên không hợp lệ.");

            if (string.IsNullOrWhiteSpace(gv.Khoa))
                throw new ArgumentException("Khoa không được để trống.");

            if (string.IsNullOrWhiteSpace(gv.Email))
                throw new ArgumentException("Email không được để trống.");
        }
    }
}