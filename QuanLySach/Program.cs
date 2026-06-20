using System;
using System.Windows.Forms;
using QuanLyDeTai.UI;

namespace QuanLyDeTai
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmQuanLyDeTai());
        }
    }
}