using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NModbus;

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

        private void FormAutoMode_Load(object sender, EventArgs e)
        {
            timer1.Start();
            AddMachineHistory("Người vận hành bấm nút [START AUTO].", "INFO");
        }
        private void FormAutoMode_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {

        }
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
        }

        private void txtTestMC_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtTestMC.Text, out int parsedValue))
            {
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Giá trị số là: {parsedValue}");
                int plcWordValue = parsedValue; // Đọc giá trị từ PLC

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
            }

        }
    }
}

