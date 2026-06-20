using System.Data.SQLite;
using QuanLyDeTai.Database;

namespace QuanLyDeTai.Repositories
{
    public abstract class BaseRepository
    {
        protected SQLiteConnection TaoKetNoi()
        {
            return DatabaseHelper.TaoKetNoi();
        }

        protected void MoKetNoi(SQLiteConnection connection)
        {
            DatabaseHelper.MoKetNoi(connection);
        }
    }
}