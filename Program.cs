using System;
using System.Windows.Forms;

namespace WindowsPrintManagement
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для суверенной оснастки Windows Print Management.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Нативный, прямой запуск нашей выверенной формы PrintForm
            // Никаких фантомных MainForm или опечаток «НиТу» из старых логов!
            Application.Run(new PrintForm());
        }
    }
}
