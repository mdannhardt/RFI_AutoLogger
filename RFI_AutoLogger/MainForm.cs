using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Device.Location;
using System.IO;

namespace RFI_AutoLogger
{
    public partial class MainDisplayForm : Form
    {
        clsRig rig;

        bool rigRspRcvd = false; // for flagging response timeouts

        int[,] sMeterLvl2Clr = {
            { 0x00, 0x66, 0x00},  // : s-meter 0        dark green
            { 0x00, 0x66, 0x00},  // : s-meter 1        dark green  
	        { 0x00, 0x99, 0x33},  // : s-meter 2        green       
	        { 0x00, 0x99, 0x33},  // : s-meter 3        green       
	        { 0x00, 0x99, 0x00},  // : s-meter 4        light green   
	        { 0x00, 0x99, 0x00},  // : s-meter 5        light green 
	        { 0xFF, 0xCC, 0x00},  // : s-meter 6        yellowish orange 
	        { 0xFF, 0xCC, 0x00},  // : s-meter 7        yellowish orange     
	        { 0xFF, 0x99, 0x00},  // : s-meter 8        orange           
	        { 0xCC, 0x66, 0x00},  // : s-meter 9        brown       
	        { 0xFF, 0x33, 0x00},  // : s-meter +10      red      
	        { 0x00, 0x00, 0x00},  // : s-meter +20      black         
	        { 0x00, 0x00, 0x00},  // : s-meter +30      black    
	        { 0x00, 0x00, 0x00},  // : s-meter +40      black    
	        { 0x00, 0x00, 0x00},  // : s-meter +50      black     
	        { 0x00, 0x00, 0x00},  // : s-meter +60      black    
        };

        bool bLogging = false;
        StreamWriter swLogFile;

        double totalDistance = 0;  // Incremented upon logging a record.
        UInt32 recordsLogged = 0;
        Int32 lastSmeterValue = 0;
        GeoCoordinate coorLastLog = new GeoCoordinate(0, 0); // Lat/Long of last log record.
        GeoCoordinate coorLastTripPtn = new GeoCoordinate(0, 0); // Lat/Long of last coor used to calc trip distance

        clsConfigurationData cfgData = new clsConfigurationData();

        public MainDisplayForm()
        {
            InitializeComponent();
            initialize();
        }

        private void initialize()
        {
            cfgData.LoadConfigurationData();

            try
            {
                // Create and open the rig com port
                switch (cfgData.rigSelect)
                {
                    case "FT817":
                    case "FT857":
                        rig = new clsFT857D(cfgData.rigCommPort, Convert.ToInt32(cfgData.rigBaud));
                        this.rig.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.rigDataRcvd);
                        rig.Open();
                        break;

                    case "FT891":
                        rig = new clsFT891(cfgData.rigCommPort, Convert.ToInt32(cfgData.rigBaud));
                        this.rig.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.rigDataRcvd);
                        rig.Open();
                        break;

                    default:
                        MessageBox.Show("No or an invalid rig selected. Check configuration.");
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Can't open " + cfgData.rigSelect + " rig comm port.");
            }

            // Open the GPS comm port
            try
            {
                gpsCommPort.PortName = cfgData.gpsCommPort;
                gpsCommPort.BaudRate = Convert.ToInt32(cfgData.gpsBaud);
                gpsCommPort.DataBits = 8;
                gpsCommPort.StopBits = System.IO.Ports.StopBits.One;
                gpsCommPort.Parity = System.IO.Ports.Parity.None;

                gpsCommPort.Open();
            }
            catch
            {
                MessageBox.Show("Can't open selected GPS comm port.");
            }

            // Setup the rig polling timer
            timerPollRig.Interval = cfgData.rigPollRate;
            timerPollRig.Enabled = true;

            SetDistanceDeltaText("0");
            SetLogDistanceText("0");
            SetTripDistanceText("0");
            SetReadingsLoggedText("0");
            SetReadingsLoggedText("0");

            setEnables();
        }

        private void btnCfg_Click(object sender, EventArgs e)
        {
            timerPollRig.Enabled = false;
            rig.Close();
            gpsCommPort.Close();
            CfgForm cfg = new CfgForm();
            cfg.StartPosition = FormStartPosition.CenterParent;
            cfg.ShowDialog();
            // reload configuration incase it has changed.
            initialize();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            DateTime dt = DateTime.Now;

            totalDistance = 0;
            recordsLogged = 0;
            SetDistanceDeltaText("0");
            SetLogDistanceText("0");
            SetTripDistanceText("0");
            SetReadingsLoggedText("0");
            SetReadingsLoggedText("0");

            // Build the default file path name. Open the logfile
            String logFilePath = cfgData.logDirectory + "\\RFI_log_" +
                        dt.Year.ToString("d2") + dt.Month.ToString("d2") + dt.Day.ToString("d2") +
                        dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + ".KML";

            // Format the filename based on user selection
            switch (cbFileName.SelectedIndex)
            {
                case 0: // default
                    break;
                case 1: // use the user's note as filename
                    logFilePath = cfgData.logDirectory + "\\" + tbLogNote.Text + ".KML";
                    break;
                case 2: // date time + user's note as filename.
                    logFilePath = cfgData.logDirectory + "\\" +
                     dt.Year.ToString("d2") + dt.Month.ToString("d2") + dt.Day.ToString("d2") +
                     dt.Hour.ToString("d2") + dt.Minute.ToString("d2") + dt.Second.ToString("d2") + "_" +
                     tbLogNote.Text + ".KML";
                    break;
            }

            try
            {
                // Build the XML header line
                String strDesc = tbLogNote.Text + " " + dt.Year.ToString("d2") + '.' + dt.Month.ToString("d2") + '.' +
                    dt.Day.ToString("d2") + ' ' + dt.Hour.ToString("d2") + ':' + dt.Minute.ToString("d2");
                String xmlHdrLn2 =
                    "<kml xmlns=\"http://www.opengis.net/kml/2.2\" xmlns:gx=\"http://www.google.com/kml/ext/2.2\"><Document><description>Export from RFI_AutoLogger</description><Folder><open>1</open><name>" +
                    strDesc + "</name>";

                // Create new logfile
                swLogFile = new StreamWriter(logFilePath);
                // Write the XML header lines
                swLogFile.WriteLine("<?xml version=\"1.0\"?>");
                swLogFile.WriteLine(xmlHdrLn2);

                bLogging = true;
                tbCurrentLog.Text = logFilePath;
            }
            catch
            {
                bLogging = false;
                MessageBox.Show("Unable to open: " + logFilePath);
            }

            setEnables();
            btnStopLogging.Focus();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            // Stop logging
            bLogging = false;

            // Add the XML closure line
            swLogFile.WriteLine("</Folder></Document></kml>");
            // Close the log file
            swLogFile.Flush();
            swLogFile.Dispose();
            swLogFile = null;

            coorLastLog.Latitude = 0; coorLastLog.Longitude = 0;
            SetSlowdowText(false, 0);
            setEnables();
            btnStartLogging.Focus();
        }

        private void setEnables()
        {
            btnStartLogging.Enabled = !bLogging;
            btnStopLogging.Enabled = bLogging;
            btnCfg.Enabled = !bLogging;
        }

        /// <summary>
        /// Read rig's s-meter on the timer tick
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timerPollRig_Tick(object sender, EventArgs e)
        {
            if (rigRspRcvd == false)
                SetSmeterText("No response from rig");

            rigRspRcvd = false;

            try
            {
                rig.SendReadSmeter();
            }
            catch
            {
                rigCommPortError();
            }
        }

        // Get a byte of data from the rig port
        private void rigDataRcvd(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            rigRspRcvd = true;

            if (rig == null || rig.IsOpen == false)
                return;

            lastSmeterValue = rig.ProcessSmeterRsp();
            SetSmeterText(rig.ToSMeterString(lastSmeterValue));
        }

        private void rigCommPortError()
        {
            timerPollRig.Enabled = false;
            try
            {
                rig.Close();
            }
            catch
            {
                MessageBox.Show("Rig comm port error.");
            }
            finally
            {
                MessageBox.Show("Check settings. Can not use selected rig comm port.");
                setEnables();
            }
        }

        /// <summary>
        /// GPS data stream has been received.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gpsDataRcvd(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            double lat_ddmm, long_ddmm;

            if (gpsCommPort == null || gpsCommPort.IsOpen == false)
                return;

            // Get the next NMEA 0183 Sentence then parse
            string rsp = gpsCommPort.ReadLine();

            // Verify the checksum
            if ( valid_NMEA_Checksum(rsp) == false)
            {
                // log an error
                SetLatLongText( "csum error");
                return;
            }

            // format checks
            if ( rsp[0] != '$')
            {
                // log error
                SetLatLongText("Missing start $");
                return;
            }

            string[] words = rsp.Split(',');

            /// Process only those messages we are interested in: locatoin
            switch( words[0])
            {
                case "$GPGGA":
                    try
                    {
                        // Check the GPS quality before using the data
                        if (Convert.ToInt32(words[6]) == 0)
                        {
                            SetDistanceDeltaText("---");
                            SetLogDistanceText("---");
                            SetGpsStatusText(words[6] + ", " + words[7]);
                            SetLatLongText("No GPS Fix");
                            return;
                        }

                        lat_ddmm = Convert.ToDouble(words[2]);
                        if (words[3] == "S")
                            lat_ddmm *= -1;
                        long_ddmm = Convert.ToDouble(words[4]);
                        if (words[5] == "W")
                            long_ddmm *= -1;
                    }
                    catch
                    {
                        // Log a conversion error
                        SetLatLongText("Exception converting lat/long");
                        return;
                    }
                    break;
                default:
                    // Ingore others
//                    SetLatLongText("Unspported message type" + words[0]);
                    return;
            }

            // NMEA 0183 lat/long are in DDMM.MMMMM format. Need to convert to DD.DDDD
            lat_ddmm /= 100;
            long_ddmm /= 100;
            double latitude = (Int32)lat_ddmm + (lat_ddmm - (Int32)lat_ddmm) / .60;
            double longitude = (Int32)long_ddmm + (long_ddmm - (Int32)long_ddmm) / .60;
            GeoCoordinate gpsCoor = new GeoCoordinate(Math.Round(latitude, 7), Math.Round(longitude, 7));

            // Update trip distance is moved sufficient amount
            double deltaDistance = 0;
            if (coorLastTripPtn.Latitude == 0)
                coorLastTripPtn = new GeoCoordinate(latitude, longitude);
            else
            {
                // update trip distance every 10m
                deltaDistance = coorLastTripPtn.GetDistanceTo(gpsCoor); // m
                if (deltaDistance > 10)
                {
                    totalDistance += deltaDistance / 1000; // km
                    coorLastTripPtn = gpsCoor;
                    SetTripDistanceText(totalDistance.ToString("F3"));
                }
            }

            // Calc. distance traveled from last logged location
            deltaDistance = 0;
            if (coorLastLog.Latitude == 0)
                coorLastLog = new GeoCoordinate(latitude, longitude);
            else
                deltaDistance = coorLastLog.GetDistanceTo(gpsCoor); // m

            // Update display
            SetDistanceDeltaText(deltaDistance.ToString("F3"));
            SetGpsStatusText(words[6] + ", " + words[7]);
            SetLatLongText( gpsCoor.Latitude.ToString("F8") + ", " + gpsCoor.Longitude.ToString("F8"));

            // Log if moved sufficient distance
            if ( deltaDistance >= cfgData.logDistance && bLogging == true)
            {
                SetLogDistanceText(deltaDistance.ToString("F3"));

                logRecord(gpsCoor);

                // save this reading
                coorLastLog = gpsCoor;

 //               SetSlowdowText(true, (Int32)deltaDistance);
 //               SetSlowdowText(deltaDistance > cfgData.logDistance * 1.5, (Int32)deltaDistance);
            }
        }

        private void logRecord(GeoCoordinate gpsCoor)
        {
            // Convert the s-meter reading to a color level
            int clrLvl = 0;
            clrLvl = rig.SelectSMeterClrLvl(lastSmeterValue);
 
            String iconStr = String.Format("http://caltopo.com/icon.png?cfg=point%2C{0:X2}{1:X2}{2:X2}%231.0",
                sMeterLvl2Clr[clrLvl, 0], sMeterLvl2Clr[clrLvl, 1], sMeterLvl2Clr[clrLvl, 2]);

            String logStr = String.Format(
                "<Placemark><Style><IconStyle><Icon><href>{0}</href></Icon></IconStyle></Style><description/><name>{1:d}</name><Point><coordinates>{2:f14},{3:f14},0</coordinates></Point></Placemark>",
                iconStr, lastSmeterValue, gpsCoor.Longitude, gpsCoor.Latitude);

            try
            {
                swLogFile.WriteLine(logStr);
                recordsLogged++;
                SetReadingsLoggedText(recordsLogged.ToString());
            }
            catch
            {

            }
        }

        private bool valid_NMEA_Checksum(String msg)
        {
            char Character;
            int calcCsum = 0;
            int csumInx = 0;
            int i;              // loop counter

            //foreach(char Character in sentence)
            for (i = 0; i < msg.Length; ++i)
            {
                Character = msg[i];
                switch (Character)
                {
                    case '$':
                        // Ignore the dollar sign
                        break;
                    case '*':
                        // Save the checksum index
                        csumInx = i + 1;
                        // Stop processing before the asterisk
                        i = msg.Length;
                        continue;
                    default:
                        // Is this the first value for the checksum?
                        if (calcCsum == 0)
                        {
                            // Yes. Set the checksum to the value
                            calcCsum = Character;
                        }
                        else
                        {
                            // No. XOR the checksum with this character's value
                            calcCsum = calcCsum ^ Character;
                        }
                        break;
                }
            }

            string csumStr = msg.Substring(csumInx,2);
            int msgCsum = Int32.Parse(csumStr, System.Globalization.NumberStyles.HexNumber);

            // Return the checksum
            return (calcCsum == msgCsum);

        } // calc_NEMA_Checksum()

        public delegate void SetLatLongTextCallback(string text);
        private void SetLatLongText(string text)
        {
            // InvokeRequired required compares the thread ID of the
            // calling thread to the thread ID of the creating thread.
            // If these threads are different, it returns true.
            if (this.tbLatLong.InvokeRequired)
            {
                SetLatLongTextCallback d = new SetLatLongTextCallback(SetLatLongText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbLatLong.Text = text;
            }
        }

        public delegate void SetDistanceDeltaTextCallback(string text);
        private void SetDistanceDeltaText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetDistanceDeltaTextCallback d = new SetDistanceDeltaTextCallback(SetDistanceDeltaText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbDistanceDelta.Text = text;
            }
        }

        public delegate void SetLogDistanceTextCallback(string text);
        private void SetLogDistanceText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetLogDistanceTextCallback d = new SetLogDistanceTextCallback(SetLogDistanceText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbLogDistance.Text = text;
            }
        }

        public delegate void SetTripDistanceTextCallback(string text);
        private void SetTripDistanceText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetTripDistanceTextCallback d = new SetTripDistanceTextCallback(SetTripDistanceText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbTripDistance.Text = text;
            }
        }

        public delegate void SetReadingsLoggedTextCallback(string text);
        private void SetReadingsLoggedText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetReadingsLoggedTextCallback d = new SetReadingsLoggedTextCallback(SetReadingsLoggedText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbReadingsLoggedCnt.Text = text;
            }
        }

        public delegate void SetGpsStatusTextCallback(string text);
        private void SetGpsStatusText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetGpsStatusTextCallback d = new SetGpsStatusTextCallback(SetGpsStatusText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbGpsStatus.Text = text;
            }
        }

        public delegate void SetSlowdowTextCallback(bool enable, Int32 delta);
        private void SetSlowdowText(bool enable, Int32 delta)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetSlowdowTextCallback d = new SetSlowdowTextCallback(SetSlowdowText);
                this.Invoke(d, new object[] { enable, delta });
            }
            else
            {
                lbSlowDown.Text = String.Format("Slow Down. Last delta {0}m.", delta);//, cfgData.logDistance);
                lbSlowDown.Visible = enable;
            }
        }

        public delegate void SetSmeterTextCallback(string text);
        private void SetSmeterText(string text)
        {
            if (this.tbLogDistance.InvokeRequired)
            {
                SetSmeterTextCallback d = new SetSmeterTextCallback(SetSmeterText);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.tbSmeterValue.Text = text;
                tbSmeterValue.ForeColor = Color.Red; // Doesn't work?
            }
        }

        private void About_Click(object sender, EventArgs e)
        {
            AboutBox ab = new AboutBox();
            ab.ShowDialog();
        }
    }
}
