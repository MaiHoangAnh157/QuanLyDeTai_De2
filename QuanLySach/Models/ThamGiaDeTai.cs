using System;

namespace QuanLyDeTai.Models
{
    public class ThamGiaDeTai
    {
        private int soGioThamGia;

        public string MaTG { get; set; }
        public string MaGV { get; set; }
        public string MaDT { get; set; }
        public int NamThamGia { get; set; }

        public int SoGioThamGia
        {
            get { return soGioThamGia; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Số giờ tham gia không được âm.");
                soGioThamGia = value;
            }
        }

        public GiangVien GiangVien { get; set; }
        public DeTai DeTai { get; set; }

        public ThamGiaDeTai()
        {
        }

        public ThamGiaDeTai(string maTG, string maGV, string maDT, int namThamGia, int soGioThamGia)
        {
            MaTG = maTG;
            MaGV = maGV;
            MaDT = maDT;
            NamThamGia = namThamGia;
            SoGioThamGia = soGioThamGia;
        }
    }
}