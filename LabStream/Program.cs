using System;
using System.Windows.Forms;

namespace LabStream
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
            Application.SetCompatibleTextRenderingDefault(false);

            // Pick what to run: the Laboratory Exercise (FrmLab1) or the Challenge Exercise (FrmRegistration)
            DialogResult challenge = MessageBox.Show(
                "Run the Challenge Exercise (FrmRegistration)?\n\nYes = Challenge Exercise\nNo = Laboratory Exercise (FrmLab1)",
                "LabStream", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (challenge == DialogResult.Yes)
                Application.Run(new FrmRegistration());
            else
                Application.Run(new FrmLab1());
        }
    }
}