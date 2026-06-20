using System;

namespace QuanLyDeTai.Models
{
    public class DeTai
    {
        private string maDT;

        public string MaDT
        {
            get { return maDT; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Mã đề tài không được để trống.");
                maDT = value;
            }
        }

        public string TenDT { get; set; }
        public string LinhVuc { get; set; }
        public string CapDeTai { get; set; }
        public int NamThucHien { get; set; }

        public DeTai()
        {
        }

        public DeTai(string maDT, string tenDT)
        {
            MaDT = maDT;
            TenDT = tenDT;
        }

        public DeTai(string maDT, string tenDT, string linhVuc, string capDeTai, int namThucHien)
            : this(maDT, tenDT)
        {
            LinhVuc = linhVuc;
            CapDeTai = capDeTai;
            NamThucHien = namThucHien;
        }

        public virtual string HienThiThongTin()
        {
            return MaDT + " - " + TenDT + " - " + LinhVuc;
        }

        public override string ToString()
        {
            return TenDT;
        }
    }
}