using System;
using System.IO;
using System.Windows.Forms;

namespace LabStream
{
    public partial class FrmLab1 : Form
    {
        public FrmLab1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // 3a. Declare an instance of FrmFileName and call ShowDialog()
            FrmFileName.SetFileName = null;
            FrmFileName frmFileName = new FrmFileName();
            frmFileName.ShowDialog();

            // The dialog was closed without clicking Okay: nothing to save
            if (string.IsNullOrEmpty(FrmFileName.SetFileName))
                return;

            // 3b. Get the value of the TextBox named txtInput
            string getInput = txtInput.Text;

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, FrmFileName.SetFileName)))
            {
                outputFile.WriteLine(getInput);
                Console.WriteLine(getInput);
            }

            MessageBox.Show("Saved to:\n" + Path.Combine(docPath, FrmFileName.SetFileName),
                            "FrmLab1", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}