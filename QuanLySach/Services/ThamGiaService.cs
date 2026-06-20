using System;
using System.Collections.Generic;
using QuanLyDeTai.Models;
using QuanLyDeTai.Repositories;

namespace QuanLyDeTai.Services
{
    public class ThamGiaService
    {
        private readonly ThamGiaRepository repository = new ThamGiaRepository();

        public List<ThamGiaDeTai> LayDanhSach()
        {
            return repository.LayDanhSach();
        }

        public List<ThamGiaDeTai> LayDeTaiTheoGiangVien(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                throw new ArgumentException("Vui lòng chọn giảng viên.");

            return repository.LayDeTaiTheoGiangVien(maGV);
        }

        public void Them(ThamGiaDeTai tg)
        {
            KiemTra(tg);
            repository.Them(tg);
        }

        public void Sua(ThamGiaDeTai tg)
        {
            KiemTra(tg);
            repository.Sua(tg);
        }

        public void Xoa(string maTG)
        {
            if (string.IsNullOrWhiteSpace(maTG))
                throw new ArgumentException("Vui lòng chọn mã tham gia cần xóa.");

            repository.Xoa(maTG);
        }

        private void KiemTra(ThamGiaDeTai tg)
        {
            if (tg == null)
                throw new ArgumentException("Dữ liệu tham gia đề tài không hợp lệ.");

            if (string.IsNullOrWhiteSpace(tg.MaTG))
                throw new ArgumentException("Mã tham gia không được để trống.");

            if (string.IsNullOrWhiteSpace(tg.MaGV))
                throw new ArgumentException("Vui lòng chọn giảng viên.");

            if (string.IsNullOrWhiteSpace(tg.MaDT))
                throw new ArgumentException("Vui lòng chọn đề tài.");

            if (tg.NamThamGia <= 0)
                throw new ArgumentException("Năm tham gia không hợp lệ.");
        }
    }
}