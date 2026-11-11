using HslCommunication.Core;
using HslCommunication.Profinet.Melsec;
using Newtonsoft.Json;
using NModbus;
using NModbus.Device;
using Presentation.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Office.Core;

namespace Presentation.Forms
{
    public partial class FormConnection : Form
    {

        public FormConnection()
        {
            InitializeComponent();
            this.FormClosing += FormConnection_FormClosing;

        }

        private void FormConnection_Load(object sender, EventArgs e)
        {
            NapCauHinh();
            timer1.Start();
        }
        private void FormConnection_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Timer stopped CONNECTION");

            timer1.Stop();
        }
        private Control[] CacOCanLuu()
        {
            return new Control[] { txtIPAddress, cbbListPLC, txtPort, txtFloatD200, txtD100, txtD0
           , txtTimeOut, txtGetDevice, txtGetIpAddress, txtGetPort, txtTimeConnected, txtInformationConnect, };


        }

        public FormConnection FormHienThi { get; set; }


        private void NapCauHinh()
        {
            string duongDan = Path.Combine(Application.StartupPath, "config.json");
            if (!File.Exists(duongDan)) return;
            var bang = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(duongDan));
            if (bang == null) return;
            foreach (Control c in CacOCanLuu())
            {
                if (bang.TryGetValue(c.Name, out string giaTri))
                    c.Text = giaTri;
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string IpAddress = txtIPAddress.Text?.Trim() ?? string.Empty;
            int.TryParse(txtPort.Text?.Trim(), out int port);
            // int port = int.TryParse(txtPort.Text?.Trim(), out int parsedPort) ? parsedPort : 5007;
            await PLCConnect.Instance.ConnectAsync(IpAddress, port);


            btnConnect.Enabled = false;
            txtTimeConnected.Text = "Đang kiểm tra...";
            txtTimeConnected.ForeColor = Color.Black;

            Stopwatch sw = Stopwatch.StartNew();
            bool ok = await PLCConnect.Instance.ConnectAsync(txtIPAddress.Text, int.Parse(txtPort.Text));
            sw.Stop();

            btnConnect.Enabled = true;

            if (ok)
            {
                txtTimeConnected.ForeColor = Color.FromArgb(21, 87, 36);
                txtTimeConnected.Text = sw.ElapsedMilliseconds + " ms";
                txtInformationConnect.Text = "Kết nối thành công  •  1 thiết bị đang hoạt động  •  Cập nhật lần cuối: "
    + DateTime.Now.ToString("HH:mm:ss, dd/MM/yyyy");
            }
            else
            {
                txtTimeConnected.ForeColor = Color.FromArgb(114, 28, 36);
                txtTimeConnected.Text = "Không kết nối được";
            }
        }



        private async void buttonDisconnect_Click(object sender, EventArgs e)
        {
            await PLCConnect.Instance.DisconnectAsync();
        }
        public static int numberPLC;

        private void comboBoxCPUType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // check xem đang chọn loại PLC nào
            string selectedPlc = cbbListPLC.SelectedItem?.ToString() ?? string.Empty;
            if (selectedPlc.Contains("Mitsubishi FX5U"))
            {
                //txtPort.Clear();
                txtPort.Text = "5002";

                numberPLC = 1;
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Loại PLC Chọn là: {numberPLC}");

            }
            else if (selectedPlc.Contains("Siemens S7-1200"))
            {
                txtPort.Text = "102";
                numberPLC = 2;
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Loại PLC Chọn là: {numberPLC}");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        bool CtrlConnectPLC = false;
        bool controlErr;

        private async void timer1_Tick(object sender, EventArgs e)
        {
            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            controlErr = PLCConnect.Instance.controlErrConnect;
            //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: CtrlConnectPLC: {PLCConnect.Instance.IsConnected}");
            //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: controlErr: {controlErr}");

            if (PLCConnect.Instance.IsConnected == true)
            {
                lblStatusConnectPLC.Text = "✓  ĐÃ KẾT NỐI - Ổn định";
                //lblStatusConnectPLC.ForeColor = Color.Green;
                lblStatusConnectPLC.BackColor = Color.FromArgb(212, 237, 218);
                lblStatusConnectPLC.ForeColor = Color.FromArgb(21, 87, 36);
                lblStatusConnectPLC.Font = new Font(lblStatusConnectPLC.Font, FontStyle.Bold);
                lblStatusConnectPLC.Location = new Point(300, 16);
            }

            //else if (controlErr == true && CtrlConnectPLC == false)
            else if (controlErr == true && PLCConnect.Instance.IsConnected == false)
            {
                lblStatusConnectPLC.Text = "KẾT NỐI THẤT BẠI";
                lblStatusConnectPLC.BackColor = Color.FromArgb(248, 215, 218); // đỏ nhạt
                lblStatusConnectPLC.ForeColor = Color.FromArgb(114, 28, 36);
                lblStatusConnectPLC.Font = new Font(lblStatusConnectPLC.Font, FontStyle.Bold);
                lblStatusConnectPLC.Location = new Point(340, 16);

            }
            //else if (controlErr == false && CtrlConnectPLC == false)
            else
            {
                lblStatusConnectPLC.Text = "CHƯA KẾT NỐI";
                lblStatusConnectPLC.BackColor = Color.FromArgb(248, 215, 218); // đỏ nhạt
                lblStatusConnectPLC.ForeColor = Color.FromArgb(114, 28, 36);
                lblStatusConnectPLC.Font = new Font(lblStatusConnectPLC.Font, FontStyle.Bold);
                lblStatusConnectPLC.Location = new Point(350, 16);
            }



            if (CtrlConnectPLC == true)
            {
                //bool? Q01Status = await ReadPLC.ReadBitAsync("Q0.1");
                //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Status Q0.1: {Q01Status}");

                //panelQ01.BackColor = Q01Status == true ? Color.Green : Color.Red;


                //short? valD10 = await ReadPLC.ReadWorkAsync("D10");
                //if (valD10.HasValue)
                //{
                //    txtReadD10.Text = valD10.Value.ToString();
                //}
                //else
                //{
                //    txtReadD10.Text = "Error"; // Hoặc để trống "" nếu đọc thất bại
                //}

                //txtReadD10.Text = (await ReadPLC.ReadWorkAsync("D10"))?.ToString() ?? "";
                //txtReadDworkD100.Text = (await ReadPLC.ReadDWorkAsync("D100"))?.ToString() ?? "";
                //txtReadFloadD200.Text = (await ReadPLC.ReadFloatAsync("D200"))?.ToString() ?? "";





            }
        }

        private void txtIPAddress_TextChanged(object sender, EventArgs e)
        {

        }
        private bool _trangThaiM01 = false;

        private async void button1_Click(object sender, EventArgs e)
        {
            //if (CtrlConnectPLC == true)
            //{
            //    bool valueToWrite = !_trangThaiM01;


            //    bool isSuccess = await WritePLC.WriteBitAsync("M0.0", valueToWrite);
            //    System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Trạng thái M0.0 mới: {valueToWrite}");


            //    if (isSuccess)
            //    {
            //        _trangThaiM01 = valueToWrite;

            //        System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Trạng thái M0.0 mới: {_trangThaiM01}");

            //        panelText.BackColor = _trangThaiM01 ? Color.Green : Color.Red;
            //    }
            //    else
            //    {
            //        System.Diagnostics.Debug.WriteLine("---> [DEBUG]: Ghi dữ liệu xuống PLC thất bại!");
            //    }
            //}
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private async void txtD0_TextChanged(object sender, EventArgs e)
        {
            if (!ushort.TryParse(txtD0.Text, out ushort value))
                return;
            await WritePLC.WriteWordAsync("MW5", value);
        }


        private async void txtD100_TextChanged(object sender, EventArgs e)
        {
            if (!uint.TryParse(txtD100.Text, out uint value))
                return;

            await WritePLC.WriteDWordAsync("MD100", value);
        }

        private async void txtFloatD200_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtFloatD200.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("MD200", value);
        }

        private void txtReadD10_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            txtGetDevice.Text = cbbListPLC.SelectedItem.ToString();
            txtGetIpAddress.Text = txtIPAddress.Text;
            txtGetPort.Text = txtPort.Text;


            var bang = new Dictionary<string, string>();
            foreach (Control c in CacOCanLuu())
                bang[c.Name] = c.Text;
            string duongDan = Path.Combine(Application.StartupPath, "config.json");
            File.WriteAllText(duongDan, JsonConvert.SerializeObject(bang, Formatting.Indented));
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public static int TimeOutInPut;
        private void txtTimeOut_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTimeOut.Text, out int value))
                return;
            TimeOutInPut = value;
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: TimeOutInPut: {TimeOutInPut}");
        }

        private void txtPort_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTimeConnected_Click(object sender, EventArgs e)
        {

        }

        private void panelText_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelQ01_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

