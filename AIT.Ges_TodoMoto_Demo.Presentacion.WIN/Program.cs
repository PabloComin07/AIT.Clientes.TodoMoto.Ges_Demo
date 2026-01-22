using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AIT.Ges_TodoMoto_Demo.Presentacion.WIN
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AIT.Ges_TodoMoto_Demo.Presentacion.WIN.frmPrincipal_Demo());
        }
    }
}
