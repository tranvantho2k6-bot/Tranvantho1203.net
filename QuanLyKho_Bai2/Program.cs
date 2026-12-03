using System;
using System.Windows.Forms;

namespace QuanLyKho_Bai2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmInventoryManager());
        }
    }
}
