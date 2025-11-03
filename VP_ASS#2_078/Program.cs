using System;
using System.Windows.Forms;

namespace VP_ASS_2_078
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain())
                Application.Run(new LoginForm());

        }
    }
}
