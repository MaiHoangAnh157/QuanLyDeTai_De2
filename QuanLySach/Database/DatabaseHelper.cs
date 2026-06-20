using System.Data;
using System.Data.SQLite;

namespace QuanLyDeTai.Database
{
    public static class DatabaseHelper
    {
        private static readonly string chuoiKetNoi =
            @"Data Source=C:\OOP_ST4\QuanLyDeTai.db;Version=3;";

        public static SQLiteConnection TaoKetNoi()
        {
            return new SQLiteConnection(chuoiKetNoi);
        }

        public static void MoKetNoi(SQLiteConnection connection)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();

                using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}