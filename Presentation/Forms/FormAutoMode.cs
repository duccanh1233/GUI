using Newtonsoft.Json.Linq;
using NModbus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Presentation.Forms
{
    public partial class FormAutoMode : Form
    {

        public FormAutoMode()
        {
            InitializeComponent();
            this.FormClosing += FormAutoMode_FormClosing;

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void FormAutoMode_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Timer stopped AUTO");
            timer1.Stop();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {

        }
        bool CtrlConnectPLC = false;

        private async void FormAutoMode_Load(object sender, EventArgs e)
        {
            timer1.Start();

            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            if (CtrlConnectPLC == true)
            {
                Read_FormAuto_Async();
                //Read_Bit_Async();
            }

            //timer1.Start();

            // Load lịch sử từ file khi form được tải
            if (File.Exists(_duongDanLichSu))
            {
                string[] cacDong = File.ReadAllLines(_duongDanLichSu);
                foreach (string dong in cacDong)
                {
                    Color mauDong = Color.FromArgb(15, 42, 68);

                    // Dòng nào có chữ CẢNH BÁO hoặc Lỗi thì tô đỏ lại
                    if (dong.Contains("CẢNH BÁO") || dong.Contains("Lỗi"))
                    {
                        mauDong = Color.Red;
                    }

                    listBoxStatusMC.SelectionStart = listBoxStatusMC.TextLength;
                    listBoxStatusMC.SelectionColor = mauDong;
                    listBoxStatusMC.AppendText(dong + "\n");
                }
                listBoxStatusMC.ScrollToCaret();
            }

            //AddMachineHistory("Người vận hành bấm nút [START AUTO].", "INFO");

        }
        private string _duongDanLichSu = Path.Combine(Application.StartupPath, "lichsu_formAuto.txt");

        public void AddMachineHistory(string statusDescription, string type = "INFO")
        {
            string timeStamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            string logEntry = $"[{timeStamp}] {statusDescription}";

            Color logColor = Color.FromArgb(15, 42, 68);

            if (type == "WARN") { logColor = Color.Yellow; }
            else if (type == "ERROR") { logColor = Color.Red; }
            else if (type == "SUCCESS") { logColor = Color.LightSkyBlue; }


            listBoxStatusMC.SelectionStart = listBoxStatusMC.TextLength;
            listBoxStatusMC.SelectionColor = logColor; // Áp dụng màu đã chọn
            listBoxStatusMC.AppendText(logEntry + "\n"); // Thêm văn bản và xuống dòng
            listBoxStatusMC.ScrollToCaret();

            File.AppendAllText(_duongDanLichSu, logEntry + Environment.NewLine);

        }

        private async void Read_FormAuto_Async()
        {
            await Task.Run(async () =>
            {
                short lastValueEfficiency = -1;
                int lastValueProduct = -1;
                float lastValueCycleTime = -1;
                int lastValueNumberErr = -1;


                bool? lastValueStart = null;
                bool? lastValuePause = null;
                bool? lastValueOrrigin = null;
                bool? lastValueErr = null;


                while (true)
                {
                    // Đọc giá trị từ PLC
                    short? currentValueEfficiency = await ReadPLC.ReadWorkAsync("D0");
                    int? currentValueProduct = await ReadPLC.ReadDWorkAsync("D100");
                    float? currentValueCycleTime = await ReadPLC.ReadFloatAsync("D200");
                    int? currentValueNumberErr = await ReadPLC.ReadDWorkAsync("D20");

                    //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: currentValue D0 {currentValueHieuSuat");




                    // Kiểm tra xem giá trị có tồn tại và thực sự thay đổi không
                    if (currentValueEfficiency.HasValue && currentValueEfficiency.Value != lastValueEfficiency ||
                    currentValueProduct.HasValue && currentValueProduct.Value != lastValueProduct ||
                    currentValueCycleTime.HasValue && currentValueCycleTime.Value != lastValueCycleTime ||
                    currentValueNumberErr.HasValue && currentValueNumberErr.Value != lastValueNumberErr)


                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    //if (currentValue != lastValue)
                    {
                        lastValueEfficiency = currentValueEfficiency.Value;
                        lastValueProduct = currentValueProduct.Value;
                        lastValueCycleTime = currentValueCycleTime.Value;
                        lastValueNumberErr = currentValueNumberErr.Value;


                        // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                        {
                            lblHieusuat.Text = currentValueEfficiency.ToString();
                            lblSanPham.Text = currentValueProduct.ToString();
                            lblChuky.Text = currentValueCycleTime.ToString();
                            lblNumberErr.Text = currentValueNumberErr.ToString();


                        }));

                        }
                    }











                    bool? valueStatusStart = await ReadPLC.ReadBitAsync("Y0");

                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValueStart != valueStatusStart)
                    {

                        lastValueStart = valueStatusStart;


                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms
                            this.Invoke(new Action(() =>
                        {
                            btnStartAuto.BackColor = valueStatusStart == false ? Color.FromArgb(200, 200, 200) : Color.FromArgb(46, 125, 87);
                            btnStartAuto.ForeColor = valueStatusStart == false ? Color.Black : Color.White;

                        }));

                        }
                    }

                    bool? valueStatusPause = await ReadPLC.ReadBitAsync("Y1");

                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValuePause != valueStatusPause)
                    {

                        lastValuePause = valueStatusPause;
                        // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms

                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                        {
                            btnPauseAuto.BackColor = valueStatusPause == false ? Color.FromArgb(200, 200, 200) : Color.FromArgb(255, 193, 7);
                        }));

                        }
                    }



                    bool? valueStatusOrigin = await ReadPLC.ReadBitAsync("Y2");

                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValueOrrigin != valueStatusOrigin)
                    {

                        lastValueOrrigin = valueStatusOrigin;
                        // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            this.Invoke(new Action(() =>
                        {
                            btnOriginAuto.BackColor = valueStatusOrigin == false ? Color.FromArgb(200, 200, 200) : Color.FromArgb(11, 94, 215);
                            btnOriginAuto.ForeColor = valueStatusOrigin == false ? Color.Black : Color.White;

                        }));
                        }
                    }

                    bool? valueStatusErr = await ReadPLC.ReadBitAsync("Y3");

                    // Chỉ cập nhật UI khi giá trị thực sự thay đổi
                    if (lastValueErr != valueStatusErr)
                    //if (currentValueNumberErr != 0)

                    {

                        lastValueErr = valueStatusErr;
                        // Gọi Invoke để an toàn luồng khi cập nhật giao diện WinForms
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            this.Invoke(new Action(() =>
                        {
                            if (currentValueNumberErr != 0)
                            {
                                btnResetErr.BackColor = valueStatusErr == false ? Color.FromArgb(200, 200, 200) : Color.FromArgb(181, 43, 43);
                                btnResetErr.ForeColor = valueStatusErr == false ? Color.Black : Color.White;
                                panelErr.BackColor = valueStatusErr == false ? Color.FromArgb(238, 244, 249) : Color.FromArgb(181, 43, 43);
                                btnResetErr.ForeColor = valueStatusErr == false ? Color.White : Color.Black;
                                lblNameErr.ForeColor = valueStatusErr == false ? Color.Black : Color.White;
                                pShowErr1.BackColor = valueStatusErr == false ? Color.White : Color.FromArgb(181, 43, 43);

                            }

                            switch (currentValueNumberErr)
                            {
                                case 0:
                                    lblShowErr.Text = null;
                                    lblShowErr.BackColor = Color.White;

                                    break;
                                case 1:
                                    lblShowErr.Text = "CẢNH BÁO: Lỗi xy lanh 1";
                                    lblShowErr.BackColor = Color.FromArgb(181, 43, 43);

                                    break;
                                case 2:
                                    lblShowErr.Text = "CẢNH BÁO: Lỗi xy lanh 2";
                                    lblShowErr.BackColor = Color.FromArgb(181, 43, 43);

                                    break;
                                case 3:
                                    lblShowErr.Text = "CẢNH BÁO: Lỗi servo M1";
                                    lblShowErr.BackColor = Color.FromArgb(181, 43, 43);

                                    break;
                                case 4:
                                    lblShowErr.Text = "CẢNH BÁO: Lỗi servo M2";
                                    lblShowErr.BackColor = Color.FromArgb(181, 43, 43);

                                    break;
                            }

                        }));
                        }
                    }


                    await Task.Delay(500); // Nghỉ 500ms trước khi check lại
                }
            });
        }


        public static int changeValuePLC = 0;

        private void txtTestMC_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtTestMC.Text, out int parsedValue))
            {
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Giá trị số là: {parsedValue}");
                int plcWordValue = parsedValue; // Đọc giá trị từ PLC
                changeValuePLC = plcWordValue; // Lưu giá trị vào biến toàn cục
                switch (plcWordValue)
                {
                    case 10:
                        AddMachineHistory("Khởi động hệ thống tự động...");
                        break;
                    case 20:
                        AddMachineHistory("Máy đang về gốc.");
                        break;
                    case 30:
                        AddMachineHistory("Trạm 1 đang hoạt động.");
                        break;
                    case 99:
                        AddMachineHistory("CẢNH BÁO: Lỗi xi lanh!", "ERROR");
                        break;
                }

                FormAlarm.KichAlarm(changeValuePLC);
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Giá trị số là changeValuePLC: {changeValuePLC}");
            }
        }

        private async void btnStartAuto_Click(object sender, EventArgs e)
        {
            await WritePLC.WriteBitAsync("M1", true);
        }

        private async void btnPauseAuto_Click(object sender, EventArgs e)
        {
            await WritePLC.WriteBitAsync("M2", true);
        }

        private async void btnStopAuto_Click(object sender, EventArgs e)
        {
            await WritePLC.WriteBitAsync("M3", true);

        }

        private async void btnResetErr_Click(object sender, EventArgs e)
        {
            await WritePLC.WriteBitAsync("M4", true);
        }
    }
}

