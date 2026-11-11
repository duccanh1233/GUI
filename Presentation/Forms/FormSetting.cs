using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NModbus;
using System.Configuration;

namespace Presentation.Forms
{
    public partial class FormSetting : Form
    {


        public FormSetting()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {

        }
        bool CtrlConnectPLC = false;

        private void FormSetting_Load(object sender, EventArgs e)
        {
            txtHighSpeed.Enabled = false;
            txtSpeedJog.Enabled = false;
            txtCreepSpeed.Enabled = false;
            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            if (CtrlConnectPLC == true)
            {

                ReadWirte_FormSetting_Async();


            }
        }




        private async void ReadWirte_FormSetting_Async()
        {
            await Task.Run(async () =>
            {
                float lastValueCurrentPosition = -1;
                float lastValueCurrentMoMen = -1;
                int lastValueldlErrCode = -1;
                int lastValueStatusHome = -1;
                float lastValueHighSpeed = -1;
                float lastValueCreepSpeed = -1;


                bool? lastValuePanelReadySV = null;
                bool? lastValuelblReadySV = null;

                bool? lastValuePanelSShome = null;
                bool? lastValuePanelSSLimitCW = null;
                bool? lastValuePanelSSLimitCCW = null;


                while (true)
                {

                    float? currentValueCurrentPosition = await ReadPLC.ReadFloatAsync("D500");
                    float? currentValueCurrentMoMen = await ReadPLC.ReadFloatAsync("D510");

                    float? currentValueHighSpeed = await ReadPLC.ReadFloatAsync("D530");
                    float? currentValueCreepSpeed = await ReadPLC.ReadFloatAsync("D540");

                    //txtHighSpeed.Text = (await ReadPLC.ReadFloatAsync("D530"))?.ToString() ?? "";
                    //txtCreepSpeed.Text = (await ReadPLC.ReadFloatAsync("D540"))?.ToString() ?? "";



                    if (currentValueCurrentPosition.HasValue && currentValueCurrentPosition.Value != lastValueCurrentPosition ||
                        currentValueCurrentMoMen.HasValue && currentValueCurrentMoMen.Value != lastValueCurrentMoMen
                    )
                    {
                        lastValueCurrentPosition = currentValueCurrentPosition.Value;
                        lastValueCurrentMoMen = currentValueCurrentMoMen.Value;
                        lastValueHighSpeed = currentValueHighSpeed.Value;
                        lastValueCreepSpeed = currentValueCreepSpeed.Value;


                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                            {
                                lblPosition.Text = currentValueCurrentPosition.Value.ToString();
                                lblTorque.Text = currentValueCurrentMoMen.Value.ToString();
                                txtHighSpeed.Text = currentValueHighSpeed.Value.ToString();
                                txtCreepSpeed.Text = currentValueCreepSpeed.Value.ToString();
                            }));

                        }
                    }
                    int? currentValueldlErrCode = await ReadPLC.ReadWorkAsync("D520");
                    int? currentValueStatusHome = await ReadPLC.ReadWorkAsync("D550");


                    if (currentValueldlErrCode.HasValue && currentValueldlErrCode.Value != lastValueldlErrCode ||
                        currentValueStatusHome.HasValue && currentValueStatusHome.Value != lastValueStatusHome
                    )
                    {

                        lastValueldlErrCode = currentValueldlErrCode.Value;
                        lastValueStatusHome = currentValueStatusHome.Value;

                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                            {
                                lblErrNumber.Text = currentValueldlErrCode.Value.ToString();



                                switch (currentValueldlErrCode)
                                {
                                    case 0:
                                        lblErrNumber.BackColor = Color.FromArgb(188, 243, 184);
                                        lblErrNumber.ForeColor = Color.Black;
                                        lblErrNumber.Text = "Err.000 (Normal)";

                                        break;
                                    case 1:
                                        lblErrNumber.BackColor = Color.Red;
                                        lblErrNumber.ForeColor = Color.White;
                                        lblErrNumber.Text = "Err.001";

                                        break;

                                    case 2:
                                        lblErrNumber.BackColor = Color.Red;
                                        lblErrNumber.ForeColor = Color.White;
                                        lblErrNumber.Text = "Err.002";

                                        break;

                                    case 3:
                                        lblErrNumber.BackColor = Color.Red;
                                        lblErrNumber.ForeColor = Color.White;
                                        lblErrNumber.Text = "Err.003";

                                        break;

                                    case 4:

                                        lblErrNumber.BackColor = Color.Red;
                                        lblErrNumber.ForeColor = Color.White;
                                        lblErrNumber.Text = "Err.004";

                                        break;
                                }


                                switch (currentValueStatusHome)
                                {
                                    case 0:

                                        labelStatusHome.Text = "Chưa tìm thấy gốc (Not Homed)";
                                        btnHome.BackColor = Color.FromArgb(192, 220, 244);
                                        btnHome.ForeColor = Color.FromArgb(31, 81, 124);
                                        break;
                                    case 1:

                                        labelStatusHome.Text = "Đang về gốc.....(Homing) ";
                                        btnHome.BackColor = Color.FromArgb(192, 220, 244);
                                        btnHome.ForeColor = Color.FromArgb(31, 81, 124);
                                        break;

                                    case 2:

                                        labelStatusHome.Text = "Về gốc hoàn thành (Home Done)";
                                        btnHome.BackColor = Color.FromArgb(11, 94, 215);
                                        btnHome.ForeColor = Color.White;

                                        break;


                                }
                            }));

                        }
                    }



                    bool? CurrentValuePanelReadySV = await ReadPLC.ReadBitAsync("M5");
                    bool? CurrentValuePanelSShome = await ReadPLC.ReadBitAsync("M10");
                    bool? CurrentValuePanelSSLimitCW = await ReadPLC.ReadBitAsync("M11");
                    bool? CurrentValuePanelSSLimitCCW = await ReadPLC.ReadBitAsync("M12");


                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValuePanelReadySV != CurrentValuePanelReadySV ||
                    lastValuePanelSShome != CurrentValuePanelSShome ||
                    lastValuePanelSSLimitCW != CurrentValuePanelSSLimitCW ||
                    lastValuePanelSSLimitCCW != CurrentValuePanelSSLimitCCW
                    )
                    {

                        lastValuePanelReadySV = CurrentValuePanelReadySV;
                        lastValuePanelSShome = CurrentValuePanelSShome;
                        lastValuePanelSSLimitCW = CurrentValuePanelSSLimitCW;
                        lastValuePanelSSLimitCCW = CurrentValuePanelSSLimitCCW;

                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            this.Invoke(new Action(() =>
                            {
                                panelReady.BackColor = CurrentValuePanelReadySV == false ? Color.Silver : Color.FromArgb(0, 201, 27);
                                panelStatusSSHOME.BackColor = lastValuePanelSShome == false ? Color.Silver : Color.FromArgb(0, 201, 27);
                                panelStatusSSLimitCW.BackColor = lastValuePanelSSLimitCW == false ? Color.Silver : Color.FromArgb(0, 201, 27);
                                panelStatusSSLimitCCW.BackColor = lastValuePanelSSLimitCCW == false ? Color.Silver : Color.FromArgb(0, 201, 27);
                            }));

                        }
                    }


                    bool? CurrentValuelblServoOn = await ReadPLC.ReadBitAsync("Y4");

                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValuelblReadySV != CurrentValuelblServoOn)
                    {

                        lastValuelblReadySV = CurrentValuelblServoOn;


                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms
                            this.Invoke(new Action(() =>
                            {
                                lblStatusReady.ForeColor = CurrentValuelblServoOn == false ? Color.Silver : Color.Green;
                                lblStatusReady.Text = CurrentValuelblServoOn == false ? "OFF" : "READY";

                            }));

                        }
                    }







                    await Task.Delay(500);
                }
            });
        }

        private void panelIndicator_Paint_1(object sender, PaintEventArgs e)
        {
            // Tạo vùng hình tròn vừa khít với kích thước của Panel
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelStatusSSHOME.Width, panelStatusSSHOME.Height);
            panelStatusSSHOME.Region = new Region(path);
        }

        private void panel27_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelStatusSSLimitCW.Width, panelStatusSSLimitCW.Height);
            panelStatusSSLimitCW.Region = new Region(path);
        }

        private void panel31_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelStatusSSLimitCCW.Width, panelStatusSSLimitCCW.Height);
            panelStatusSSLimitCCW.Region = new Region(path);
        }

        private void panel33_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelReady.Width, panelReady.Height);
            panelReady.Region = new Region(path);
        }

        private void btnResetErr_MouseCaptureChanged(object sender, EventArgs e)
        {

        }

        private async void btnResetErr_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M6", true);
        }

        private async void btnResetErr_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M6", false);
        }

        private async void btnServoOn_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M13", true);
        }

        private async void btnServoOn_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M13", false);

        }

        private async void btnServoOff_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M14", true);
        }

        private async void btnServoOff_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M14", false);

        }
        bool controlButtonPressed = true;

        private void button16_Click(object sender, EventArgs e)
        {
            controlButtonPressed = !controlButtonPressed;

            if (controlButtonPressed)
            {
                button16.BackColor = Color.FromArgb(232, 232, 232);
                txtHighSpeed.Enabled = false;
                txtCreepSpeed.Enabled = false;

            }
            else
            {

                button16.BackColor = Color.FromArgb(255, 242, 205);
                txtHighSpeed.Enabled = true;
                txtCreepSpeed.Enabled = true;

            }
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }
        bool controlButtonPressed2 = true;
        private void button15_Click(object sender, EventArgs e)
        {
            controlButtonPressed2 = !controlButtonPressed2;

            if (controlButtonPressed2)
            {
                button15.BackColor = Color.FromArgb(232, 232, 232);

                txtSpeedJog.Enabled = false;
            }
            else
            {
                button15.BackColor = Color.FromArgb(255, 242, 205);
                txtSpeedJog.Enabled = true;

            }
        }

        private async void txtHighSpeed_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtHighSpeed.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D530", value);
        }

        private async void txtCreepSpeed_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtCreepSpeed.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D540", value);
        }

        private async void btnHome_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M15", true);
        }

        private async void btnHome_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M15", false);
        }
    }
}

