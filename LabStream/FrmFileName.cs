using System;
using System.IO;
using System.Windows.Forms;

namespace LabStream
{
    public partial class FrmFileName : Form
    {
        // Public static string above the constructor: read by FrmLab1
        public static string SetFileName;

        public FrmFileName()
        {
            InitializeComponent();
        }

        private void btnOkay_Click(object sender, EventArgs e)
        {
            string name = txtFileName.Text.Trim();

            // A file name cannot be empty or contain characters like \ / : * ? " < > |
            if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("Please enter a valid file name.", "FrmFileName",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. Set SetFileName from txtFileName and concatenate ".txt"
            SetFileName = name + ".txt";

            // 6. Call Close() afterward
            Close();
        }
    }
}