using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RFI_AutoLogger
{
    public partial class CfgForm : Form
    {
        clsConfigurationData cfgData = new clsConfigurationData();

        public CfgForm()
        {
            InitializeComponent();
            cfgData.LoadConfigurationData();
        }

        private void CfgForm_Load(object sender, EventArgs e)
        {
            // Fill in possible comm ports ...
            foreach (String portStr in System.IO.Ports.SerialPort.GetPortNames())
            {
                cbRigPort.Items.Add(portStr);
                cbGpsPort.Items.Add(portStr);
            }
            cbRigSelect.Text = cfgData.rigSelect;
            cbRigPort.Text = cfgData.rigCommPort;
            cbRigBaud.Text = cfgData.rigBaud;
            cbGpsPort.Text = cfgData.gpsCommPort;
            cbGpsBaud.Text = cfgData.gpsBaud;
            numRigPollRate.Value = cfgData.rigPollRate;
            numLogDistance.Value = cfgData.logDistance;
            tbLogFolder.Text = cfgData.logDirectory;
        }

        private void cbRigPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cfgRigPort.Close();
            } catch
            {

            }

            cfgRigPort.PortName = cbRigPort.Text;

            try
            {
                cfgRigPort.Open();
            }
            catch
            {
                MessageBox.Show("Can't open that port.");
 //               MessageBox.Show("Can't open that port. " + ex.Message, "Error");
            }
        }

        private void cbGpsPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cfgGpsPort.Close();
            }
            catch
            {

            }

            cfgGpsPort.PortName = cbGpsPort.Text;

            try
            {
                cfgGpsPort.Open();
            }
            catch
            {
                MessageBox.Show("Can't open that port. ");
               // MessageBox.Show("Can't open that port. " + ex.Message, "Error");
            }
        }

        private void cfgForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (cfgRigPort.IsOpen == true)
                    cfgRigPort.Close();
                if (cfgGpsPort.IsOpen == true)
                    cfgGpsPort.Close();
            }
            catch
            {

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            cfgData.rigSelect = cbRigSelect.Text;
            cfgData.rigCommPort = cbRigPort.Text;
            cfgData.rigBaud = cbRigBaud.Text;
            cfgData.gpsCommPort = cbGpsPort.Text;
            cfgData.gpsBaud = cbGpsBaud.Text;
            cfgData.rigPollRate = (Int16)numRigPollRate.Value;
            cfgData.logDistance = (Int16)numLogDistance.Value;
            cfgData.logDirectory = tbLogFolder.Text;
            cfgData.SaveConfigurationData();
            this.Close();
        }

        private void btnSelectLogDirectory_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();

            // Set the help text description for the FolderBrowserDialog.
            folderBrowserDialog.Description = "Select the directory for log files.";

            // Do not allow the user to create new files via the FolderBrowserDialog.
            folderBrowserDialog.ShowNewFolderButton = false;

            // Set inital path
            if (tbLogFolder.Text.Length > 0)
            {
                folderBrowserDialog.SelectedPath = tbLogFolder.Text;
            }
            else
            {
                // Default to the My Documents folder.
                folderBrowserDialog.RootFolder = Environment.SpecialFolder.MyComputer;
            }

            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbLogFolder.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void numRigPollRate_ValueChanged(object sender, EventArgs e)
        {
            if (numRigPollRate.Value < 500 || numRigPollRate.Value > 5000 )
                MessageBox.Show("Please enter avalue between 500ms and 5000ms");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }
    }
}
