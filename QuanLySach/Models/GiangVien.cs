using System;

namespace QuanLyDeTai.Models
{
    public class GiangVien : Nguoi
    {
        private string maGV;

        public string MaGV
        {
            get { return maGV; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Mã giảng viên không được để trống.");
                maGV = value;
            }
        }

        public string Khoa { get; set; }
        public string Email { get; set; }

        public GiangVien()
        {
        }

        public GiangVien(string maGV, string hoTen, string sdt, string khoa, string email)
            : base(hoTen, sdt)
        {
            MaGV = maGV;
            Khoa = khoa;
            Email = email;
        }

        public override string LayMa()
        {
            return MaGV;
        }

        public override string HienThiThongTin()
        {
            return MaGV + " - " + base.HienThiThongTin() + " - " + Khoa;
        }

        public override string ToString()
        {
            return HoTen;
        }
    }
}