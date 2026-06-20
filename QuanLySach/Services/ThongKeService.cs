using System;
using System.Collections.Generic;
using QuanLyDeTai.Models;
using QuanLyDeTai.Repositories;

namespace QuanLyDeTai.Services
{
    public class ThongKeService
    {
        private readonly ThongKeRepository repository = new ThongKeRepository();

        public List<ThongKeGio> ThongKeTheoNam(string maGV, int nam)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                throw new ArgumentException("Vui lòng chọn giảng viên.");

            if (nam <= 0)
                throw new ArgumentException("Năm không hợp lệ.");

            return repository.ThongKeTheoNam(maGV, nam);
        }

        public List<ThongKeGio> TimNamNhieuGioNhat(string maGV)
        {
            if (string.IsNullOrWhiteSpace(maGV))
                throw new ArgumentException("Vui lòng chọn giảng viên.");

            return repository.TimNamNhieuGioNhat(maGV);
        }
    }
}