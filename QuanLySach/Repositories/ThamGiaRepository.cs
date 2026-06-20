using System.Collections.Generic;
using System.Data.SQLite;
using QuanLyDeTai.Models;

namespace QuanLyDeTai.Repositories
{
    public class ThamGiaRepository : BaseRepository
    {
        public List<ThamGiaDeTai> LayDanhSach()
        {
            List<ThamGiaDeTai> danhSach = new List<ThamGiaDeTai>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"
                    SELECT 
                        tg.MaTG,
                        tg.MaGV,
                        tg.MaDT,
                        tg.NamThamGia,
                        tg.SoGioThamGia,

                        gv.HoTen,
                        gv.SDT,
                        gv.Khoa,
                        gv.Email,

                        dt.TenDT,
                        dt.LinhVuc,
                        dt.CapDeTai,
                        dt.NamThucHien
                    FROM ThamGiaDeTai tg
                    JOIN GiangVien gv ON tg.MaGV = gv.MaGV
                    JOIN DeTai dt ON tg.MaDT = dt.MaDT";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GiangVien gv = new GiangVien
                        {
                            MaGV = reader["MaGV"].ToString(),
                            HoTen = reader["HoTen"].ToString(),
                            SDT = reader["SDT"].ToString(),
                            Khoa = reader["Khoa"].ToString(),
                            Email = reader["Email"].ToString()
                        };

                        DeTai dt = new DeTai
                        {
                            MaDT = reader["MaDT"].ToString(),
                            TenDT = reader["TenDT"].ToString(),
                            LinhVuc = reader["LinhVuc"].ToString(),
                            CapDeTai = reader["CapDeTai"].ToString(),
                            NamThucHien = int.Parse(reader["NamThucHien"].ToString())
                        };

                        ThamGiaDeTai tg = new ThamGiaDeTai
                        {
                            MaTG = reader["MaTG"].ToString(),
                            MaGV = reader["MaGV"].ToString(),
                            MaDT = reader["MaDT"].ToString(),
                            NamThamGia = int.Parse(reader["NamThamGia"].ToString()),
                            SoGioThamGia = int.Parse(reader["SoGioThamGia"].ToString()),
                            GiangVien = gv,
                            DeTai = dt
                        };

                        danhSach.Add(tg);
                    }
                }
            }

            return danhSach;
        }

        public List<ThamGiaDeTai> LayDeTaiTheoGiangVien(string maGV)
        {
            List<ThamGiaDeTai> ketQua = new List<ThamGiaDeTai>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"
                    SELECT 
                        tg.MaTG,
                        tg.MaGV,
                        tg.MaDT,
                        tg.NamThamGia,
                        tg.SoGioThamGia,

                        gv.HoTen,
                        gv.SDT,
                        gv.Khoa,
                        gv.Email,

                        dt.TenDT,
                        dt.LinhVuc,
                        dt.CapDeTai,
                        dt.NamThucHien
                    FROM ThamGiaDeTai tg
                    JOIN GiangVien gv ON tg.MaGV = gv.MaGV
                    JOIN DeTai dt ON tg.MaDT = dt.MaDT
                    WHERE tg.MaGV = @MaGV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GiangVien gv = new GiangVien
                            {
                                MaGV = reader["MaGV"].ToString(),
                                HoTen = reader["HoTen"].ToString(),
                                SDT = reader["SDT"].ToString(),
                                Khoa = reader["Khoa"].ToString(),
                                Email = reader["Email"].ToString()
                            };

                            DeTai dt = new DeTai
                            {
                                MaDT = reader["MaDT"].ToString(),
                                TenDT = reader["TenDT"].ToString(),
                                LinhVuc = reader["LinhVuc"].ToString(),
                                CapDeTai = reader["CapDeTai"].ToString(),
                                NamThucHien = int.Parse(reader["NamThucHien"].ToString())
                            };

                            ThamGiaDeTai tg = new ThamGiaDeTai
                            {
                                MaTG = reader["MaTG"].ToString(),
                                MaGV = reader["MaGV"].ToString(),
                                MaDT = reader["MaDT"].ToString(),
                                NamThamGia = int.Parse(reader["NamThamGia"].ToString()),
                                SoGioThamGia = int.Parse(reader["SoGioThamGia"].ToString()),
                                GiangVien = gv,
                                DeTai = dt
                            };

                            ketQua.Add(tg);
                        }
                    }
                }
            }

            return ketQua;
        }

        public void Them(ThamGiaDeTai tg)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"
                    INSERT INTO ThamGiaDeTai(MaTG, MaGV, MaDT, NamThamGia, SoGioThamGia)
                    VALUES(@MaTG, @MaGV, @MaDT, @NamThamGia, @SoGioThamGia)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTG", tg.MaTG);
                    cmd.Parameters.AddWithValue("@MaGV", tg.MaGV);
                    cmd.Parameters.AddWithValue("@MaDT", tg.MaDT);
                    cmd.Parameters.AddWithValue("@NamThamGia", tg.NamThamGia);
                    cmd.Parameters.AddWithValue("@SoGioThamGia", tg.SoGioThamGia);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Sua(ThamGiaDeTai tg)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"
                    UPDATE ThamGiaDeTai
                    SET MaGV = @MaGV,
                        MaDT = @MaDT,
                        NamThamGia = @NamThamGia,
                        SoGioThamGia = @SoGioThamGia
                    WHERE MaTG = @MaTG";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTG", tg.MaTG);
                    cmd.Parameters.AddWithValue("@MaGV", tg.MaGV);
                    cmd.Parameters.AddWithValue("@MaDT", tg.MaDT);
                    cmd.Parameters.AddWithValue("@NamThamGia", tg.NamThamGia);
                    cmd.Parameters.AddWithValue("@SoGioThamGia", tg.SoGioThamGia);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Xoa(string maTG)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = "DELETE FROM ThamGiaDeTai WHERE MaTG = @MaTG";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTG", maTG);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}