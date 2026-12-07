using SafraCacauMLSA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PrjSafraCacauNOVO
{
    static class Program
    {
       
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new FormTesteGraficosV2());
            Application.Run(new FrmMenuGeral());
        }
    }
}
