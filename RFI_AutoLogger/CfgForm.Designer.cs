namespace RFI_AutoLogger
{
    partial class CfgForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cbRigPort = new System.Windows.Forms.ComboBox();
            this.cbGpsPort = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.numRigPollRate = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cfgRigPort = new System.IO.Ports.SerialPort(this.components);
            this.cfgGpsPort = new System.IO.Ports.SerialPort(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numLogDistance = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSelectLogFolder = new System.Windows.Forms.Button();
            this.tbLogFolder = new System.Windows.Forms.TextBox();
            this.cbRigSelect = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.cbRigBaud = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbGpsBaud = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numRigPollRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLogDistance)).BeginInit();
            this.SuspendLayout();
            // 
            // cbRigPort
            // 
            this.cbRigPort.FormattingEnabled = true;
            this.cbRigPort.Location = new System.Drawing.Point(192, 42);
            this.cbRigPort.Margin = new System.Windows.Forms.Padding(4);
            this.cbRigPort.Name = "cbRigPort";
            this.cbRigPort.Size = new System.Drawing.Size(160, 24);
            this.cbRigPort.TabIndex = 2;
            this.cbRigPort.SelectedIndexChanged += new System.EventHandler(this.cbRigPort_SelectedIndexChanged);
            // 
            // cbGpsPort
            // 
            this.cbGpsPort.FormattingEnabled = true;
            this.cbGpsPort.Location = new System.Drawing.Point(190, 108);
            this.cbGpsPort.Margin = new System.Windows.Forms.Padding(4);
            this.cbGpsPort.Name = "cbGpsPort";
            this.cbGpsPort.Size = new System.Drawing.Size(160, 24);
            this.cbGpsPort.TabIndex = 4;
            this.cbGpsPort.SelectedIndexChanged += new System.EventHandler(this.cbGpsPort_SelectedIndexChanged);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(71, 310);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(233, 28);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save Program Settings";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(62, 178);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 17);
            this.label2.TabIndex = 10;
            this.label2.Text = "Set Rig Poll Rate:";
            // 
            // numRigPollRate
            // 
            this.numRigPollRate.Location = new System.Drawing.Point(190, 173);
            this.numRigPollRate.Margin = new System.Windows.Forms.Padding(4);
            this.numRigPollRate.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numRigPollRate.Minimum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numRigPollRate.Name = "numRigPollRate";
            this.numRigPollRate.Size = new System.Drawing.Size(65, 22);
            this.numRigPollRate.TabIndex = 6;
            this.numRigPollRate.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numRigPollRate.ValueChanged += new System.EventHandler(this.numRigPollRate_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(75, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Rig Comm Port:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 117);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = "GPS Comm Port:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(259, 178);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 17);
            this.label4.TabIndex = 20;
            this.label4.Text = "(ms)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(258, 212);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 17);
            this.label5.TabIndex = 23;
            this.label5.Text = "(m)";
            // 
            // numLogDistance
            // 
            this.numLogDistance.Location = new System.Drawing.Point(190, 207);
            this.numLogDistance.Margin = new System.Windows.Forms.Padding(4);
            this.numLogDistance.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numLogDistance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLogDistance.Name = "numLogDistance";
            this.numLogDistance.Size = new System.Drawing.Size(65, 22);
            this.numLogDistance.TabIndex = 7;
            this.numLogDistance.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 212);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(154, 17);
            this.label6.TabIndex = 21;
            this.label6.Text = "Minimum Log Distance:";
            // 
            // btnSelectLogFolder
            // 
            this.btnSelectLogFolder.Location = new System.Drawing.Point(18, 241);
            this.btnSelectLogFolder.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelectLogFolder.Name = "btnSelectLogFolder";
            this.btnSelectLogFolder.Size = new System.Drawing.Size(132, 28);
            this.btnSelectLogFolder.TabIndex = 8;
            this.btnSelectLogFolder.Text = "Select Log Folder";
            this.btnSelectLogFolder.UseVisualStyleBackColor = true;
            this.btnSelectLogFolder.Click += new System.EventHandler(this.btnSelectLogDirectory_Click);
            // 
            // tbLogFolder
            // 
            this.tbLogFolder.Location = new System.Drawing.Point(14, 278);
            this.tbLogFolder.Margin = new System.Windows.Forms.Padding(4);
            this.tbLogFolder.Name = "tbLogFolder";
            this.tbLogFolder.ReadOnly = true;
            this.tbLogFolder.Size = new System.Drawing.Size(329, 22);
            this.tbLogFolder.TabIndex = 25;
            this.tbLogFolder.TabStop = false;
            // 
            // cbRigSelect
            // 
            this.cbRigSelect.FormattingEnabled = true;
            this.cbRigSelect.Items.AddRange(new object[] {
            "FT817",
            "FT857",
            "FT891"});
            this.cbRigSelect.Location = new System.Drawing.Point(192, 12);
            this.cbRigSelect.Margin = new System.Windows.Forms.Padding(4);
            this.cbRigSelect.Name = "cbRigSelect";
            this.cbRigSelect.Size = new System.Drawing.Size(160, 24);
            this.cbRigSelect.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(109, 18);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 17);
            this.label7.TabIndex = 26;
            this.label7.Text = "Rig Type:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(71, 347);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(233, 28);
            this.button1.TabIndex = 10;
            this.button1.Text = "Cancel";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbRigBaud
            // 
            this.cbRigBaud.AutoCompleteCustomSource.AddRange(new string[] {
            "4800",
            "9600",
            "19200.",
            "38400",
            "57600",
            "115200"});
            this.cbRigBaud.FormattingEnabled = true;
            this.cbRigBaud.Items.AddRange(new object[] {
            "4800",
            "9600",
            "38400",
            "57600",
            "115200"});
            this.cbRigBaud.Location = new System.Drawing.Point(192, 74);
            this.cbRigBaud.Margin = new System.Windows.Forms.Padding(4);
            this.cbRigBaud.Name = "cbRigBaud";
            this.cbRigBaud.Size = new System.Drawing.Size(160, 24);
            this.cbRigBaud.TabIndex = 3;
            this.cbRigBaud.Text = "38400";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(75, 80);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(104, 17);
            this.label8.TabIndex = 27;
            this.label8.Text = "Rig Baud Rate:";
            // 
            // cbGpsBaud
            // 
            this.cbGpsBaud.AutoCompleteCustomSource.AddRange(new string[] {
            "4800",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cbGpsBaud.FormattingEnabled = true;
            this.cbGpsBaud.Items.AddRange(new object[] {
            "4800",
            "9600",
            "38400",
            "57600",
            "115200"});
            this.cbGpsBaud.Location = new System.Drawing.Point(190, 140);
            this.cbGpsBaud.Margin = new System.Windows.Forms.Padding(4);
            this.cbGpsBaud.Name = "cbGpsBaud";
            this.cbGpsBaud.Size = new System.Drawing.Size(160, 24);
            this.cbGpsBaud.TabIndex = 5;
            this.cbGpsBaud.Text = "57600";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(73, 146);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 17);
            this.label9.TabIndex = 29;
            this.label9.Text = "GPS Baud Rate:";
            // 
            // CfgForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 387);
            this.Controls.Add(this.cbGpsBaud);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbRigBaud);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cbRigSelect);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbLogFolder);
            this.Controls.Add(this.btnSelectLogFolder);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.numLogDistance);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbGpsPort);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numRigPollRate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cbRigPort);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "CfgForm";
            this.Text = " Configuration";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.cfgForm_FormClosing);
            this.Load += new System.EventHandler(this.CfgForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numRigPollRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLogDistance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbRigPort;
        private System.Windows.Forms.ComboBox cbGpsPort;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numRigPollRate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.IO.Ports.SerialPort cfgRigPort;
        private System.IO.Ports.SerialPort cfgGpsPort;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numLogDistance;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSelectLogFolder;
        private System.Windows.Forms.TextBox tbLogFolder;
        private System.Windows.Forms.ComboBox cbRigSelect;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cbRigBaud;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbGpsBaud;
        private System.Windows.Forms.Label label9;
    }
}