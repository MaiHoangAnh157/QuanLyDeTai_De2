using System;

namespace QuanLyDeTai.Models
{
    public abstract class Nguoi
    {
        private string hoTen;
        private string sdt;

        public string HoTen
        {
            get { return hoTen; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Họ tên không được để trống.");
                hoTen = value;
            }
        }

        public string SDT
        {
            get { return sdt; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Số điện thoại không được để trống.");
                sdt = value;
            }
        }

        protected Nguoi()
        {
        }

        protected Nguoi(string hoTen, string sdt)
        {
            HoTen = hoTen;
            SDT = sdt;
        }

        public abstract string LayMa();

        public virtual string HienThiThongTin()
        {
            return HoTen + " - " + SDT;
        }
    }
}