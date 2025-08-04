using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace MahindraResortDMS.UI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        private static readonly Mutex Mutex = new Mutex(false, "832162e4-d476-4762-bbaa-983e28579644");  
        [STAThread]
        static void Main()
        {
            if (!Mutex.WaitOne(TimeSpan.FromSeconds(0), false))
            {
                MessageBox.Show("More than 1 instance of the application is not allowed!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMDI());
        }
    }
}
