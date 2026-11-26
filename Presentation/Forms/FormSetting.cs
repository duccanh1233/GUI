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
            AddFormSettingHistory("XÓA LỖI");
        }
        bool CtrlConnectPLC = false;


        private void FormSetting_Load(object sender, EventArgs e)
        {
            txtHighSpeed.Enabled = false;
            txtSpeedJog.Enabled = false;
            txtCreepSpeed.Enabled = false;
            txtTargetPositon.Enabled = false;
            txtProfileVelocity.Enabled = false;
            txtAcc.Enabled = false;
            txtDec.Enabled = false;
            txtPosition1.Enabled = false;
            txtSpeed1.Enabled = false;
            txtPosition2.Enabled = false;
            txtSpeed2.Enabled = false;
            txtPosition3.Enabled = false;
            txtSpeed3.Enabled = false;
            txtPosition4.Enabled = false;
            txtSpeed4.Enabled = false;




            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            if (CtrlConnectPLC == true)
            {
                ReadWirte_FormSetting_Async();
            }
            // Load lịch sử từ file khi form được tải
            if (File.Exists(_duongDanLichSu))
            {
                string[] cacDong = File.ReadAllLines(_duongDanLichSu);
                foreach (string dong in cacDong)
                {
                    listBoxStatusFormSetting.AppendText(dong + "\n");
                }
                listBoxStatusFormSetting.ScrollToCaret();
            }
        }
        // Đường dẫn đến file lưu lịch sử
        private string _duongDanLichSu = Path.Combine(Application.StartupPath, "lichsu_formsetting.txt");

        public void AddFormSettingHistory(string statusDescription, string type = "INFO")
        {
            string timeStamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            string logEntry = $"[{timeStamp}] {statusDescription}";


            // Ghi thêm vào file, để tắt app mở lại vẫn còn

            Color logColor = Color.FromArgb(15, 42, 68);

            if (type == "WARN") { logColor = Color.Yellow; }
            else if (type == "ERROR") { logColor = Color.Red; }
            else if (type == "SUCCESS") { logColor = Color.LightSkyBlue; }


            listBoxStatusFormSetting.SelectionStart = listBoxStatusFormSetting.TextLength;
            listBoxStatusFormSetting.SelectionColor = logColor; // Áp dụng màu đã chọn
            listBoxStatusFormSetting.AppendText(logEntry + "\n"); // Thêm văn bản và xuống dòng
            listBoxStatusFormSetting.ScrollToCaret();
            //Lưu vào file
            File.AppendAllText(_duongDanLichSu, logEntry + Environment.NewLine);

            //// Xóa hết nội dung đang hiện trên form
            //listBoxStatusFormSetting.Clear();

            //// Xóa luôn file đã lưu, không thì mở app lên nó sẽ nạp lại từ file
            //if (File.Exists(_duongDanLichSu))
            //{
            //    File.Delete(_duongDanLichSu);
            //}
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
                int lastValueStatusRunning = -1;


                bool? lastValuePanelReadySV = null;
                bool? lastValuelblReadySV = null;

                bool? lastValuePanelSShome = null;
                bool? lastValuePanelSSLimitCW = null;
                bool? lastValuePanelSSLimitCCW = null;


                float lastValuePosition1 = -1;
                float lastValuePosition2 = -1;
                float lastValuePosition3 = -1;
                float lastValuePosition4 = -1;

                float lastValueSpeed1 = -1;
                float lastValueSpeed2 = -1;
                float lastValueSpeed3 = -1;
                float lastValueSpeed4 = -1;

                float lastValueACC = -1;
                float lastValueDEC = -1;

                float lastSpeedJog = -1;

                float lastValueTargetPosition = -1;
                float lastValueProfileVelocitySpeed = -1;

                while (true)
                {

                    float? currentValueCurrentPosition = await ReadPLC.ReadFloatAsync("D500");
                    float? currentValueCurrentMoMen = await ReadPLC.ReadFloatAsync("D510");

                    float? currentValueHighSpeed = await ReadPLC.ReadFloatAsync("D530");
                    float? currentValueCreepSpeed = await ReadPLC.ReadFloatAsync("D540");

                    float? currentValueTargetPosition = await ReadPLC.ReadFloatAsync("D550");
                    float? currentValueProfileVelocitySpeed = await ReadPLC.ReadFloatAsync("D555");

                    float? currentValueACC = await ReadPLC.ReadFloatAsync("D560");
                    float? currentValueDEC = await ReadPLC.ReadFloatAsync("D562");

                    float? currentValuePostion1 = await ReadPLC.ReadFloatAsync("D565");
                    float? currentValueSpeed1 = await ReadPLC.ReadFloatAsync("D570");

                    float? currentValuePosition2 = await ReadPLC.ReadFloatAsync("D575");
                    float? currentValueSpeed2 = await ReadPLC.ReadFloatAsync("D580");

                    float? currentValuePosition3 = await ReadPLC.ReadFloatAsync("D585");
                    float? currentValueSpeed3 = await ReadPLC.ReadFloatAsync("D590");

                    float? currentValuePosition4 = await ReadPLC.ReadFloatAsync("D595");
                    float? currentValueSpeed4 = await ReadPLC.ReadFloatAsync("D600");

                    float? currentValueSpeedJog = await ReadPLC.ReadFloatAsync("D625");


                    //txtHighSpeed.Text = (await ReadPLC.ReadFloatAsync("D530"))?.ToString() ?? "";
                    //txtCreepSpeed.Text = (await ReadPLC.ReadFloatAsync("D540"))?.ToString() ?? "";



                    if (currentValueCurrentPosition.HasValue && currentValueCurrentPosition.Value != lastValueCurrentPosition ||
                        currentValueCurrentMoMen.HasValue && currentValueCurrentMoMen.Value != lastValueCurrentMoMen ||
                        currentValuePostion1.HasValue && currentValuePostion1.Value != lastValuePosition1 ||
                        currentValueSpeed1.HasValue && currentValueSpeed1.Value != lastValueSpeed1 ||
                        currentValuePosition2.HasValue && currentValuePosition2.Value != lastValuePosition2 ||
                        currentValueSpeed2.HasValue && currentValueSpeed2.Value != lastValueSpeed2 ||
                        currentValuePosition3.HasValue && currentValuePosition3.Value != lastValuePosition3 ||
                        currentValueSpeed3.HasValue && currentValueSpeed3.Value != lastValueSpeed3 ||
                        currentValuePosition4.HasValue && currentValuePosition4.Value != lastValuePosition4 ||
                        currentValueSpeed4.HasValue && currentValueSpeed4.Value != lastValueSpeed4 ||
                        currentValueACC.HasValue && currentValueACC.Value != lastValueACC ||
                        currentValueDEC.HasValue && currentValueDEC.Value != lastValueDEC ||
                        currentValueSpeedJog.HasValue && currentValueSpeedJog.Value != lastSpeedJog ||
                        currentValueTargetPosition.HasValue && currentValueTargetPosition.Value != lastValueTargetPosition ||
                        currentValueProfileVelocitySpeed.HasValue && currentValueProfileVelocitySpeed.Value != lastValueProfileVelocitySpeed
                    )
                    {
                        lastValueCurrentPosition = currentValueCurrentPosition.Value;
                        lastValueCurrentMoMen = currentValueCurrentMoMen.Value;

                        lastValueHighSpeed = currentValueHighSpeed.Value;
                        lastValueCreepSpeed = currentValueCreepSpeed.Value;

                        lastValuePosition1 = currentValuePostion1.Value;
                        lastValueSpeed1 = currentValueSpeed1.Value;

                        lastValuePosition2 = currentValuePosition2.Value;
                        lastValueSpeed2 = currentValueSpeed2.Value;

                        lastValuePosition3 = currentValuePosition3.Value;
                        lastValueSpeed3 = currentValueSpeed3.Value;

                        lastValuePosition4 = currentValuePosition4.Value;
                        lastValueSpeed4 = currentValueSpeed4.Value;

                        lastValueACC = currentValueACC.Value;
                        lastValueDEC = currentValueDEC.Value;

                        lastSpeedJog = currentValueSpeedJog.Value;

                        lastValueTargetPosition = currentValueTargetPosition.Value;
                        lastValueProfileVelocitySpeed = currentValueProfileVelocitySpeed.Value;


                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                            {
                                lblPosition.Text = currentValueCurrentPosition.Value.ToString();
                                lblTorque.Text = currentValueCurrentMoMen.Value.ToString();

                                txtHighSpeed.Text = currentValueHighSpeed.Value.ToString();
                                txtCreepSpeed.Text = currentValueCreepSpeed.Value.ToString();

                                txtPosition1.Text = currentValuePostion1.Value.ToString();
                                txtSpeed1.Text = currentValueSpeed1.Value.ToString();

                                txtPosition2.Text = currentValuePosition2.Value.ToString();
                                txtSpeed2.Text = currentValueSpeed2.Value.ToString();

                                txtPosition3.Text = currentValuePosition3.Value.ToString();
                                txtSpeed3.Text = currentValueSpeed3.Value.ToString();

                                txtPosition4.Text = currentValuePosition4.Value.ToString();
                                txtSpeed4.Text = currentValueSpeed4.Value.ToString();

                                txtAcc.Text = currentValueACC.Value.ToString();
                                txtDec.Text = currentValueDEC.Value.ToString();

                                txtSpeedJog.Text = currentValueSpeedJog.Value.ToString();

                                txtTargetPositon.Text = currentValueTargetPosition.Value.ToString();
                                txtProfileVelocity.Text = currentValueProfileVelocitySpeed.Value.ToString();
                            }));

                        }
                    }


                    int? currentValueldlErrCode = await ReadPLC.ReadWorkAsync("D520");
                    int? currentValueStatusHome = await ReadPLC.ReadWorkAsync("D550");
                    int? currentValueStatusRunning = await ReadPLC.ReadWorkAsync("D605");


                    if (currentValueldlErrCode.HasValue && currentValueldlErrCode.Value != lastValueldlErrCode ||
                        currentValueStatusHome.HasValue && currentValueStatusHome.Value != lastValueStatusHome ||
                        currentValueStatusRunning.HasValue && currentValueStatusRunning.Value != lastValueStatusRunning
                    )
                    {

                        lastValueldlErrCode = currentValueldlErrCode.Value;
                        lastValueStatusHome = currentValueStatusHome.Value;
                        lastValueStatusRunning = currentValueStatusRunning.Value;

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


                                switch (currentValueStatusRunning)
                                {
                                    case 0:

                                        lblRunning.Text = "Sẵn sàng (Ready)";
                                        lblRunning.ForeColor = Color.ForestGreen;
                                        break;
                                    case 1:

                                        lblRunning.Text = "Đang chạy (Running) ";
                                        lblRunning.ForeColor = Color.FromArgb(230, 126, 0);

                                        break;

                                    case 2:

                                        lblRunning.Text = "Đã tới vị trí hoàn thành (Done)";
                                        lblRunning.ForeColor = Color.ForestGreen;
                                        break;

                                    case 3:

                                        lblRunning.Text = "Đã lấy tọa độ vị trí 1";
                                        lblRunning.ForeColor = Color.FromArgb(31, 81, 124);
                                        break;

                                    case 4:

                                        lblRunning.Text = "Đã lấy tọa độ vị trí 2";
                                        lblRunning.ForeColor = Color.FromArgb(31, 81, 124);
                                        break;

                                    case 5:

                                        lblRunning.Text = "Đã lấy tọa độ vị trí 3";
                                        lblRunning.ForeColor = Color.FromArgb(31, 81, 124);
                                        break;

                                    case 6:

                                        lblRunning.Text = "Đã lấy tọa độ vị trí 4";
                                        lblRunning.ForeColor = Color.FromArgb(31, 81, 124);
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
        bool controlButtonPressed3 = true;
        private async void button14_Click(object sender, EventArgs e)
        {
            controlButtonPressed3 = !controlButtonPressed3;

            if (controlButtonPressed3)
            {
                button14.BackColor = Color.FromArgb(232, 232, 232);

                txtTargetPositon.Enabled = false;
                txtProfileVelocity.Enabled = false;
                txtAcc.Enabled = false;
                txtDec.Enabled = false;
                txtPosition1.Enabled = false;
                txtSpeed1.Enabled = false;
                txtPosition2.Enabled = false;
                txtSpeed2.Enabled = false;
                txtPosition3.Enabled = false;
                txtSpeed3.Enabled = false;
                txtPosition4.Enabled = false;
                txtSpeed4.Enabled = false;
            }
            else
            {

                button14.BackColor = Color.FromArgb(255, 242, 205);

                txtTargetPositon.Enabled = true;
                txtProfileVelocity.Enabled = true;
                txtAcc.Enabled = true;
                txtDec.Enabled = true;
                txtPosition1.Enabled = true;
                txtSpeed1.Enabled = true;
                txtPosition2.Enabled = true;
                txtSpeed2.Enabled = true;
                txtPosition3.Enabled = true;
                txtSpeed3.Enabled = true;
                txtPosition4.Enabled = true;
                txtSpeed4.Enabled = true;
                await ChonVitri(0);
                await ResetTatCaVitri();

            }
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

        private async void txtTargetPositon_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtTargetPositon.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D550", value);
        }

        private async void txtProfileVelocity_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtProfileVelocity.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D555", value);
        }

        private async void txtAcc_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtAcc.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D560", value);
        }

        private async void txtDec_TextChanged(object sender, EventArgs e)
        {

            if (!float.TryParse(txtDec.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D562", value);

        }

        private async void txtPosition1_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtPosition1.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D565", value);
        }

        private async void txtSpeed1_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtSpeed1.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D570", value);
        }

        private async void txtPosition2_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtPosition2.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D575", value);
        }

        private async void txtSpeed2_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtSpeed2.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D580", value);
        }

        private async void txtPosition3_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtPosition3.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D585", value);
        }

        private async void txtSpeed3_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtSpeed3.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D590", value);
        }



        private async void txtPosition4_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtPosition4.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D595", value);
        }

        private async void txtSpeed4_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtSpeed4.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D600", value);
        }

        private void btnStartPositon_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory($"RUN POSITION {PositionSelected} ");

        }

        private void btnServoOn_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory("BẬT SERVO");

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory("VỀ VỊ TRÍ HOME");

        }

        private async void btnStartPositon_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M20", true);
        }

        private async void btnStartPositon_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M20", false);
        }



        private async void btnPosition1_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonVitri(1);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi chọn vị trí 1: {ex.Message}");
            }
        }

        private async void btnPosition2_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonVitri(2);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi chọn vị trí 2: {ex.Message}");
            }
        }

        private async void btnPosition3_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonVitri(3);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi chọn vị trí 3: {ex.Message}");
            }
        }

        private async void btnPosition4_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonVitri(4);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi chọn vị trí 4: {ex.Message}");
            }
        }
        //Async task để await việc reset tất cả các vị trí và cập nhật giao diện người dùng một cách an toàn.
        //Async viod không chờ sẽ thực hiện liền.
        private async Task ResetTatCaVitri()
        {
            await WritePLC.WriteBitAsync("M605", false);
            await WritePLC.WriteBitAsync("M610", false);
            await WritePLC.WriteBitAsync("M615", false);
            await WritePLC.WriteBitAsync("M620", false);

            btnPosition1.BackColor = Color.FromArgb(232, 232, 232);
            lblP1.BackColor = Color.FromArgb(232, 232, 232);
            lblSP1.BackColor = Color.FromArgb(232, 232, 232);
            lblP1.ForeColor = Color.FromArgb(15, 23, 42);
            lblSP1.ForeColor = Color.FromArgb(15, 23, 42);
            txtPosition1.BackColor = Color.White;
            txtSpeed1.BackColor = Color.White;
            lblP1.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            lblSP1.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtPosition1.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtSpeed1.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);




            btnPosition2.BackColor = Color.FromArgb(232, 232, 232);
            lblP2.BackColor = Color.FromArgb(232, 232, 232);
            lblSP2.BackColor = Color.FromArgb(232, 232, 232);
            lblP2.ForeColor = Color.FromArgb(15, 23, 42);
            lblSP2.ForeColor = Color.FromArgb(15, 23, 42);
            txtPosition2.BackColor = Color.White;
            txtSpeed2.BackColor = Color.White;
            lblP2.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            lblSP2.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtPosition2.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtSpeed2.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);



            btnPosition3.BackColor = Color.FromArgb(232, 232, 232);
            lblP3.BackColor = Color.FromArgb(232, 232, 232);
            lblSP3.BackColor = Color.FromArgb(232, 232, 232);
            lblP3.ForeColor = Color.FromArgb(15, 23, 42);
            lblSP3.ForeColor = Color.FromArgb(15, 23, 42);
            txtPosition3.BackColor = Color.White;
            txtSpeed3.BackColor = Color.White;
            lblP3.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            lblSP3.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtPosition3.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtSpeed3.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);


            btnPosition4.BackColor = Color.FromArgb(232, 232, 232);
            lblP4.BackColor = Color.FromArgb(232, 232, 232);
            lblSP4.BackColor = Color.FromArgb(232, 232, 232);
            lblP4.ForeColor = Color.FromArgb(15, 23, 42);
            lblSP4.ForeColor = Color.FromArgb(15, 23, 42);
            txtPosition4.BackColor = Color.White;
            txtSpeed4.BackColor = Color.White;
            lblP4.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            lblSP4.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtPosition4.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            txtSpeed4.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);


        }
        int PositionSelected = 0;
        private async Task ChonVitri(int GetsoVitri)
        {
            PositionSelected = GetsoVitri;
            if (controlButtonPressed3)
            {
                await ResetTatCaVitri();

                switch (GetsoVitri)
                {
                    case 1:
                        await WritePLC.WriteBitAsync("M605", true);

                        btnPosition1.BackColor = Color.FromArgb(192, 227, 255);
                        lblP1.BackColor = Color.FromArgb(192, 227, 255);
                        lblSP1.BackColor = Color.FromArgb(192, 227, 255);
                        lblP1.ForeColor = Color.FromArgb(31, 81, 124);
                        lblSP1.ForeColor = Color.FromArgb(31, 81, 124);
                        txtPosition1.BackColor = Color.FromArgb(128, 190, 249);
                        txtSpeed1.BackColor = Color.FromArgb(128, 190, 249);
                        lblP1.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        lblSP1.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtPosition1.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtSpeed1.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);


                        break;
                    case 2:
                        await WritePLC.WriteBitAsync("M610", true);

                        btnPosition2.BackColor = Color.FromArgb(192, 227, 255);
                        lblP2.BackColor = Color.FromArgb(192, 227, 255);
                        lblSP2.BackColor = Color.FromArgb(192, 227, 255);
                        lblP2.ForeColor = Color.FromArgb(31, 81, 124);
                        lblSP2.ForeColor = Color.FromArgb(31, 81, 124);
                        txtPosition2.BackColor = Color.FromArgb(128, 190, 249);
                        txtSpeed2.BackColor = Color.FromArgb(128, 190, 249);
                        lblP2.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        lblSP2.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtPosition2.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtSpeed2.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);

                        break;
                    case 3:
                        await WritePLC.WriteBitAsync("M615", true);

                        btnPosition3.BackColor = Color.FromArgb(192, 227, 255);
                        lblP3.BackColor = Color.FromArgb(192, 227, 255);
                        lblSP3.BackColor = Color.FromArgb(192, 227, 255);
                        lblP3.ForeColor = Color.FromArgb(31, 81, 124);
                        lblSP3.ForeColor = Color.FromArgb(31, 81, 124);
                        txtPosition3.BackColor = Color.FromArgb(128, 190, 249);
                        txtSpeed3.BackColor = Color.FromArgb(128, 190, 249);
                        lblP3.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        lblSP3.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtPosition3.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtSpeed3.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);

                        break;
                    case 4:
                        await WritePLC.WriteBitAsync("M620", true);

                        btnPosition4.BackColor = Color.FromArgb(192, 227, 255);
                        lblP4.BackColor = Color.FromArgb(192, 227, 255);
                        lblSP4.BackColor = Color.FromArgb(192, 227, 255);
                        lblP4.ForeColor = Color.FromArgb(31, 81, 124);
                        lblSP4.ForeColor = Color.FromArgb(31, 81, 124);
                        txtPosition4.BackColor = Color.FromArgb(128, 190, 249);
                        txtSpeed4.BackColor = Color.FromArgb(128, 190, 249);
                        lblP4.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        lblSP4.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtPosition4.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                        txtSpeed4.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);

                        break;
                }
            }
        }

        private async void txtSpeedJog_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtTargetPositon.Text, out float value))
                return;

            await WritePLC.WriteDWordFloatAsync("D625", value);
        }

        private async void btnJOG1_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M630", true);

        }

        private async void btnJOG1_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M630", false);

        }

        private async void btnJOG2_MouseDown(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M635", true);
        }

        private async void btnJOG2_MouseUp(object sender, MouseEventArgs e)
        {
            await WritePLC.WriteBitAsync("M635", false);
        }

        private async void btnJogging_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonCheDoChayJogg(1);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Chế độ chay 1: {ex.Message}");
            }
        }

        private async void btnInching_Click(object sender, EventArgs e)
        {
            try
            {
                await ChonCheDoChayJogg(2);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Chế độ chay 2: {ex.Message}");
            }

        }
        private async Task ResetTatCaCheDoChay()
        {
            await WritePLC.WriteBitAsync("M640", false);
            await WritePLC.WriteBitAsync("M645", false);
            btnJogging.BackColor = Color.FromArgb(232, 232, 232);
            btnInching.BackColor = Color.FromArgb(232, 232, 232);
            btnJogging.ForeColor = Color.FromArgb(15, 23, 42);
            btnInching.ForeColor = Color.FromArgb(15, 23, 42);
            btnJogging.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            btnInching.Font = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);

        }
        private async Task ChonCheDoChayJogg(int GetcheDoChay)
        {
            await ResetTatCaCheDoChay();
            switch (GetcheDoChay)
            {
                case 1:
                    await WritePLC.WriteBitAsync("M640", true);
                    btnJogging.BackColor = Color.FromArgb(192, 220, 244);
                    btnJogging.ForeColor = Color.FromArgb(31, 81, 124);
                    btnJogging.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);

                    break;
                case 2:
                    await WritePLC.WriteBitAsync("M645", true);
                    btnInching.BackColor = Color.FromArgb(192, 220, 244);
                    btnInching.ForeColor = Color.FromArgb(31, 81, 124);
                    btnInching.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                    break;
            }
        }

        private void btnServoOff_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory("TẮT SERVO");

        }

        private void btnJOG1_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory("JOG--");

        }

        private void btnJOG2_Click(object sender, EventArgs e)
        {
            AddFormSettingHistory("JOG++");

        }

        private void lblPosition_Click(object sender, EventArgs e)
        {

        }
    }
}

