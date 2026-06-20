using System.Collections.Generic;
using System.Data.SQLite;
using QuanLyDeTai.Models;

namespace QuanLyDeTai.Repositories
{
    public class ThongKeRepository : BaseRepository
    {
        public List<ThongKeGio> ThongKeTheoNam(string maGV, int nam)
        {
            List<ThongKeGio> ketQua = new List<ThongKeGio>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"SELECT gv.MaGV, gv.HoTen, tg.NamThamGia,
                                      SUM(tg.SoGioThamGia) AS TongSoGio
                               FROM ThamGiaDeTai tg
                               JOIN GiangVien gv ON tg.MaGV = gv.MaGV
                               WHERE tg.MaGV = @MaGV AND tg.NamThamGia = @Nam
                               GROUP BY gv.MaGV, gv.HoTen, tg.NamThamGia";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
                    cmd.Parameters.AddWithValue("@Nam", nam);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ketQua.Add(new ThongKeGio
                            {
                                MaGV = reader["MaGV"].ToString(),
                                HoTen = reader["HoTen"].ToString(),
                                Nam = int.Parse(reader["NamThamGia"].ToString()),
                                TongSoGio = int.Parse(reader["TongSoGio"].ToString())
                            });
                        }
                    }
                }
            }

            return ketQua;
        }

        public List<ThongKeGio> TimNamNhieuGioNhat(string maGV)
        {
            List<ThongKeGio> ketQua = new List<ThongKeGio>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"SELECT gv.MaGV, gv.HoTen, tg.NamThamGia,
                                      SUM(tg.SoGioThamGia) AS TongSoGio
                               FROM ThamGiaDeTai tg
                               JOIN GiangVien gv ON tg.MaGV = gv.MaGV
                               WHERE tg.MaGV = @MaGV
                               GROUP BY gv.MaGV, gv.HoTen, tg.NamThamGia
                               ORDER BY TongSoGio DESC
                               LIMIT 1";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ketQua.Add(new ThongKeGio
                            {
                                MaGV = reader["MaGV"].ToString(),
                                HoTen = reader["HoTen"].ToString(),
                                Nam = int.Parse(reader["NamThamGia"].ToString()),
                                TongSoGio = int.Parse(reader["TongSoGio"].ToString())
                            });
                        }
                    }
                }
            }

            return ketQua;
        }
    }
}