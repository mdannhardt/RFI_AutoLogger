namespace RFI_AutoLogger
{
    partial class MainDisplayForm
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
            this.timerPollRig = new System.Windows.Forms.Timer(this.components);
            this.rigCommPort = new System.IO.Ports.SerialPort(this.components);
            this.gpsCommPort = new System.IO.Ports.SerialPort(this.components);
            this.btnStartLogging = new System.Windows.Forms.Button();
            this.btnStopLogging = new System.Windows.Forms.Button();
            this.tbSmeterValue = new System.Windows.Forms.TextBox();
            this.btnCfg = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbLatLong = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbLogDistance = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbTripDistance = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbReadingsLoggedCnt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tbCurrentLog = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbGpsStatus = new System.Windows.Forms.TextBox();
            this.btnAbout = new System.Windows.Forms.Button();
            this.lbSlowDown = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbLogNote = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbFileName = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tbDistanceDelta = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // timerPollRig
            // 
            this.timerPollRig.Interval = 500;
            this.timerPollRig.Tick += new System.EventHandler(this.timerPollRig_Tick);
            // 
            // rigCommPort
            // 
            this.rigCommPort.PortName = "COM21";
            this.rigCommPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.rigDataRcvd);
            // 
            // gpsCommPort
            // 
            this.gpsCommPort.PortName = "COM22";
            this.gpsCommPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.gpsDataRcvd);
            // 
            // btnStartLogging
            // 
            this.btnStartLogging.Enabled = false;
            this.btnStartLogging.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartLogging.Location = new System.Drawing.Point(99, 411);
            this.btnStartLogging.Margin = new System.Windows.Forms.Padding(4);
            this.btnStartLogging.Name = "btnStartLogging";
            this.btnStartLogging.Size = new System.Drawing.Size(345, 62);
            this.btnStartLogging.TabIndex = 1;
            this.btnStartLogging.Text = "Start Logging";
            this.btnStartLogging.UseVisualStyleBackColor = true;
            this.btnStartLogging.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStopLogging
            // 
            this.btnStopLogging.Enabled = false;
            this.btnStopLogging.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopLogging.Location = new System.Drawing.Point(452, 411);
            this.btnStopLogging.Margin = new System.Windows.Forms.Padding(4);
            this.btnStopLogging.Name = "btnStopLogging";
            this.btnStopLogging.Size = new System.Drawing.Size(345, 62);
            this.btnStopLogging.TabIndex = 2;
            this.btnStopLogging.Text = "Stop Logging";
            this.btnStopLogging.UseVisualStyleBackColor = true;
            this.btnStopLogging.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // tbSmeterValue
            // 
            this.tbSmeterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSmeterValue.ForeColor = System.Drawing.Color.Red;
            this.tbSmeterValue.Location = new System.Drawing.Point(185, 50);
            this.tbSmeterValue.Margin = new System.Windows.Forms.Padding(4);
            this.tbSmeterValue.Name = "tbSmeterValue";
            this.tbSmeterValue.ReadOnly = true;
            this.tbSmeterValue.Size = new System.Drawing.Size(612, 53);
            this.tbSmeterValue.TabIndex = 11;
            this.tbSmeterValue.TabStop = false;
            // 
            // btnCfg
            // 
            this.btnCfg.Location = new System.Drawing.Point(763, 5);
            this.btnCfg.Margin = new System.Windows.Forms.Padding(4);
            this.btnCfg.Name = "btnCfg";
            this.btnCfg.Size = new System.Drawing.Size(115, 33);
            this.btnCfg.TabIndex = 5;
            this.btnCfg.Text = "Connfiguration";
            this.btnCfg.UseVisualStyleBackColor = true;
            this.btnCfg.Click += new System.EventHandler(this.btnCfg_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 17);
            this.label1.TabIndex = 13;
            this.label1.Text = "Last S-Meter Reading:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 17);
            this.label2.TabIndex = 15;
            this.label2.Text = "Current Lat/Long:";
            // 
            // tbLatLong
            // 
            this.tbLatLong.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLatLong.Location = new System.Drawing.Point(185, 114);
            this.tbLatLong.Margin = new System.Windows.Forms.Padding(4);
            this.tbLatLong.Name = "tbLatLong";
            this.tbLatLong.ReadOnly = true;
            this.tbLatLong.Size = new System.Drawing.Size(612, 53);
            this.tbLatLong.TabIndex = 14;
            this.tbLatLong.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(53, 291);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 17);
            this.label3.TabIndex = 17;
            this.label3.Text = "Last Log Distance:";
            // 
            // tbLogDIstance
            // 
            this.tbLogDistance.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLogDistance.Location = new System.Drawing.Point(185, 255);
            this.tbLogDistance.Margin = new System.Windows.Forms.Padding(4);
            this.tbLogDistance.Name = "tbLogDIstance";
            this.tbLogDistance.ReadOnly = true;
            this.tbLogDistance.Size = new System.Drawing.Size(207, 53);
            this.tbLogDistance.TabIndex = 16;
            this.tbLogDistance.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(453, 290);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 17);
            this.label4.TabIndex = 19;
            this.label4.Text = "Apprx Dist Logged:";
            // 
            // tbTripDistance
            // 
            this.tbTripDistance.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTripDistance.Location = new System.Drawing.Point(591, 255);
            this.tbTripDistance.Margin = new System.Windows.Forms.Padding(4);
            this.tbTripDistance.Name = "tbTripDistance";
            this.tbTripDistance.ReadOnly = true;
            this.tbTripDistance.Size = new System.Drawing.Size(207, 53);
            this.tbTripDistance.TabIndex = 18;
            this.tbTripDistance.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(53, 361);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 17);
            this.label5.TabIndex = 21;
            this.label5.Text = "Readings Logged:";
            // 
            // tbReadingsLoggedCnt
            // 
            this.tbReadingsLoggedCnt.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbReadingsLoggedCnt.Location = new System.Drawing.Point(185, 326);
            this.tbReadingsLoggedCnt.Margin = new System.Windows.Forms.Padding(4);
            this.tbReadingsLoggedCnt.Name = "tbReadingsLoggedCnt";
            this.tbReadingsLoggedCnt.ReadOnly = true;
            this.tbReadingsLoggedCnt.Size = new System.Drawing.Size(207, 53);
            this.tbReadingsLoggedCnt.TabIndex = 20;
            this.tbReadingsLoggedCnt.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(399, 290);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 17);
            this.label6.TabIndex = 22;
            this.label6.Text = "m";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(805, 290);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 17);
            this.label7.TabIndex = 23;
            this.label7.Text = "km";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 561);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 17);
            this.label8.TabIndex = 25;
            this.label8.Text = "Current Log:";
            // 
            // tbCurrentLog
            // 
            this.tbCurrentLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCurrentLog.Location = new System.Drawing.Point(13, 586);
            this.tbCurrentLog.Margin = new System.Windows.Forms.Padding(4);
            this.tbCurrentLog.Name = "tbCurrentLog";
            this.tbCurrentLog.ReadOnly = true;
            this.tbCurrentLog.ShortcutsEnabled = false;
            this.tbCurrentLog.Size = new System.Drawing.Size(867, 30);
            this.tbCurrentLog.TabIndex = 24;
            this.tbCurrentLog.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(51, 218);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(126, 17);
            this.label9.TabIndex = 27;
            this.label9.Text = "Quality, Sat Count:";
            // 
            // tbGpsStatus
            // 
            this.tbGpsStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbGpsStatus.Location = new System.Drawing.Point(185, 182);
            this.tbGpsStatus.Margin = new System.Windows.Forms.Padding(4);
            this.tbGpsStatus.Name = "tbGpsStatus";
            this.tbGpsStatus.ReadOnly = true;
            this.tbGpsStatus.Size = new System.Drawing.Size(207, 53);
            this.tbGpsStatus.TabIndex = 26;
            this.tbGpsStatus.TabStop = false;
            // 
            // btnAbout
            // 
            this.btnAbout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(6)))));
            this.btnAbout.Location = new System.Drawing.Point(12, 5);
            this.btnAbout.Margin = new System.Windows.Forms.Padding(4);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(61, 33);
            this.btnAbout.TabIndex = 28;
            this.btnAbout.Text = "About";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.About_Click);
            // 
            // lbSlowDown
            // 
            this.lbSlowDown.AutoSize = true;
            this.lbSlowDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSlowDown.ForeColor = System.Drawing.Color.Red;
            this.lbSlowDown.Location = new System.Drawing.Point(404, 351);
            this.lbSlowDown.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbSlowDown.Name = "lbSlowDown";
            this.lbSlowDown.Size = new System.Drawing.Size(151, 29);
            this.lbSlowDown.TabIndex = 29;
            this.lbSlowDown.Text = "Slow Down!";
            this.lbSlowDown.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(15, 502);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 17);
            this.label10.TabIndex = 30;
            this.label10.Text = "Log File Note:";
            // 
            // tbLogNote
            // 
            this.tbLogNote.Location = new System.Drawing.Point(119, 492);
            this.tbLogNote.Margin = new System.Windows.Forms.Padding(4);
            this.tbLogNote.Name = "tbLogNote";
            this.tbLogNote.Size = new System.Drawing.Size(677, 22);
            this.tbLogNote.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 530);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(103, 17);
            this.label11.TabIndex = 31;
            this.label11.Text = "Log File Name:";
            // 
            // cbFileName
            // 
            this.cbFileName.FormattingEnabled = true;
            this.cbFileName.Items.AddRange(new object[] {
            "Default (Date/Time)",
            "File Note",
            "Date/Time + File Note"});
            this.cbFileName.Location = new System.Drawing.Point(119, 524);
            this.cbFileName.Margin = new System.Windows.Forms.Padding(4);
            this.cbFileName.Name = "cbFileName";
            this.cbFileName.Size = new System.Drawing.Size(232, 24);
            this.cbFileName.TabIndex = 4;
            this.cbFileName.Text = "Default (Date/Time)";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(805, 217);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(19, 17);
            this.label12.TabIndex = 34;
            this.label12.Text = "m";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(477, 218);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(104, 17);
            this.label13.TabIndex = 33;
            this.label13.Text = "Delta Distance:";
            // 
            // tbDistanceDelta
            // 
            this.tbDistanceDelta.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbDistanceDelta.Location = new System.Drawing.Point(591, 182);
            this.tbDistanceDelta.Margin = new System.Windows.Forms.Padding(4);
            this.tbDistanceDelta.Name = "tbDistanceDelta";
            this.tbDistanceDelta.ReadOnly = true;
            this.tbDistanceDelta.Size = new System.Drawing.Size(207, 53);
            this.tbDistanceDelta.TabIndex = 32;
            this.tbDistanceDelta.TabStop = false;
            // 
            // MainDisplayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(891, 626);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.tbDistanceDelta);
            this.Controls.Add(this.cbFileName);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.tbLogNote);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lbSlowDown);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tbGpsStatus);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbCurrentLog);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbReadingsLoggedCnt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbTripDistance);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbLogDistance);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbLatLong);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCfg);
            this.Controls.Add(this.tbSmeterValue);
            this.Controls.Add(this.btnStopLogging);
            this.Controls.Add(this.btnStartLogging);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "MainDisplayForm";
            this.Text = "RFI Automatic Logging Application";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerPollRig;
        private System.IO.Ports.SerialPort rigCommPort;
        private System.IO.Ports.SerialPort gpsCommPort;
        private System.Windows.Forms.Button btnStartLogging;
        private System.Windows.Forms.Button btnStopLogging;
        private System.Windows.Forms.TextBox tbSmeterValue;
        private System.Windows.Forms.Button btnCfg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbLatLong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbLogDistance;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbTripDistance;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbReadingsLoggedCnt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbCurrentLog;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbGpsStatus;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Label lbSlowDown;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbLogNote;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbFileName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbDistanceDelta;
    }
}

