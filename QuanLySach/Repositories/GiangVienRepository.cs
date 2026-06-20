using System.Collections.Generic;
using System.Data.SQLite;
using QuanLyDeTai.Models;

namespace QuanLyDeTai.Repositories
{
    public class GiangVienRepository : BaseRepository
    {
        public List<GiangVien> LayDanhSach()
        {
            List<GiangVien> danhSach = new List<GiangVien>();

            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = "SELECT MaGV, HoTen, SDT, Khoa, Email FROM GiangVien";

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

                        danhSach.Add(gv);
                    }
                }
            }

            return danhSach;
        }

        public void Them(GiangVien gv)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"INSERT INTO GiangVien(MaGV, HoTen, SDT, Khoa, Email)
                               VALUES(@MaGV, @HoTen, @SDT, @Khoa, @Email)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", gv.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", gv.HoTen);
                    cmd.Parameters.AddWithValue("@SDT", gv.SDT);
                    cmd.Parameters.AddWithValue("@Khoa", gv.Khoa);
                    cmd.Parameters.AddWithValue("@Email", gv.Email);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Sua(GiangVien gv)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = @"UPDATE GiangVien
                               SET HoTen = @HoTen,
                                   SDT = @SDT,
                                   Khoa = @Khoa,
                                   Email = @Email
                               WHERE MaGV = @MaGV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", gv.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", gv.HoTen);
                    cmd.Parameters.AddWithValue("@SDT", gv.SDT);
                    cmd.Parameters.AddWithValue("@Khoa", gv.Khoa);
                    cmd.Parameters.AddWithValue("@Email", gv.Email);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Xoa(string maGV)
        {
            using (SQLiteConnection conn = TaoKetNoi())
            {
                MoKetNoi(conn);

                string sql = "DELETE FROM GiangVien WHERE MaGV = @MaGV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}