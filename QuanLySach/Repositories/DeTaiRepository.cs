using System.Collections.Generic;
using System.Data.SQLite;
using QuanLyDeTai.Models;

namespace QuanLyDeTai.Repositories
{
    public class DeTaiRepository : BaseRepository
    {
        public List<DeTai> LayDanhSach()
        {
            List<DeTai> danhSach = new List<DeTai>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = "SELECT MaDT, TenDT, LinhVuc, CapDeTai, NamThucHien FROM DeTai";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DeTai dt = new DeTai
                        {
                            MaDT = reader["MaDT"].ToString(),
                            TenDT = reader["TenDT"].ToString(),
                            LinhVuc = reader["LinhVuc"].ToString(),
                            CapDeTai = reader["CapDeTai"].ToString(),
                            NamThucHien = int.Parse(reader["NamThucHien"].ToString())
                        };

                        danhSach.Add(dt);
                    }
                }
            }

            return danhSach;
        }

        public void Them(DeTai dt)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"INSERT INTO DeTai(MaDT, TenDT, LinhVuc, CapDeTai, NamThucHien)
                               VALUES(@MaDT, @TenDT, @LinhVuc, @CapDeTai, @NamThucHien)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDT", dt.MaDT);
                    cmd.Parameters.AddWithValue("@TenDT", dt.TenDT);
                    cmd.Parameters.AddWithValue("@LinhVuc", dt.LinhVuc);
                    cmd.Parameters.AddWithValue("@CapDeTai", dt.CapDeTai);
                    cmd.Parameters.AddWithValue("@NamThucHien", dt.NamThucHien);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Sua(DeTai dt)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"UPDATE DeTai
                               SET TenDT = @TenDT,
                                   LinhVuc = @LinhVuc,
                                   CapDeTai = @CapDeTai,
                                   NamThucHien = @NamThucHien
                               WHERE MaDT = @MaDT";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDT", dt.MaDT);
                    cmd.Parameters.AddWithValue("@TenDT", dt.TenDT);
                    cmd.Parameters.AddWithValue("@LinhVuc", dt.LinhVuc);
                    cmd.Parameters.AddWithValue("@CapDeTai", dt.CapDeTai);
                    cmd.Parameters.AddWithValue("@NamThucHien", dt.NamThucHien);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Xoa(string maDT)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = "DELETE FROM DeTai WHERE MaDT = @MaDT";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDT", maDT);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<DeTai> TimKiem(string tuKhoa)
        {
            List<DeTai> ketQua = new List<DeTai>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"SELECT MaDT, TenDT, LinhVuc, CapDeTai, NamThucHien
                               FROM DeTai
                               WHERE MaDT LIKE @TuKhoa
                                  OR TenDT LIKE @TuKhoa
                                  OR LinhVuc LIKE @TuKhoa
                                  OR CapDeTai LIKE @TuKhoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DeTai dt = new DeTai
                            {
                                MaDT = reader["MaDT"].ToString(),
                                TenDT = reader["TenDT"].ToString(),
                                LinhVuc = reader["LinhVuc"].ToString(),
                                CapDeTai = reader["CapDeTai"].ToString(),
                                NamThucHien = int.Parse(reader["NamThucHien"].ToString())
                            };

                            ketQua.Add(dt);
                        }
                    }
                }
            }

            return ketQua;
        }
    }
}