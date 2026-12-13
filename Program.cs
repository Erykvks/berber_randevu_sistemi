using System;
using System.Windows.Forms;
using berber_randevu_sistemi.Formlar;

namespace berber_randevu_sistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}