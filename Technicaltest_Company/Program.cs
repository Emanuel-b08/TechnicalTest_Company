using System;
using System.Windows.Forms;

namespace Technicaltest_Company
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Abrir el formulario principal (antes Form1, ahora FormCompanyList)
            Application.Run(new FormCompanyList());
        }
    }
}
