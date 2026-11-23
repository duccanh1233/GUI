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

namespace Presentation.Forms
{
    public partial class FormAlarm : Form
    {

        public FormAlarm()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void FormAlarm_Load(object sender, EventArgs e)
        {
            NapAlarmTuFile();

            dataGrdvAlarm.RowHeadersWidth = 50;
            dataGrdvAlarm.RowPostPaint += dataGrdvAlarm_RowPostPaint;

            dataGrdvAlarm.SelectionChanged += dgvAlarm_SelectionChanged;
            LoadDateFilterComboBox();
            UpdateErrorSummary();

            // FormAlarm được load, kiểm tra xem có giá trị trong HangDoiAlarm không, nếu có thì thêm vào bảng
            while (HangDoiAlarm.Count > 0)
            {
                int giaTri = HangDoiAlarm[0];
                HangDoiAlarm.RemoveAt(0);
                ThemAlarm(giaTri);
            }

        }
        private void dataGrdvAlarm_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // STT = số hàng + 1, hàng đầu tiên là 1
            string stt = (e.RowIndex + 1).ToString();

            e.Graphics.DrawString(stt, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black,
                e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + 4);
        }

        private string _fileAlarm = Path.Combine(Application.StartupPath, "lichsu_alarm.csv");

        // Lưu tất cả các dòng trong bảng ra file
        private void LuuAlarmRaFile()
        {
            using (StreamWriter sw = new StreamWriter(_fileAlarm, false, new UTF8Encoding(true)))
            {
                sw.WriteLine("Thời gian,Mã lỗi,Thiết bị,Nội dung,Mức độ,Trạng thái");
                foreach (DataGridViewRow dong in dataGrdvAlarm.Rows)
                {
                    if (dong.IsNewRow) continue;
                    sw.WriteLine(string.Join(",",
                        dong.Cells[0].Value?.ToString(),
                        dong.Cells[1].Value?.ToString(),
                        dong.Cells[2].Value?.ToString(),
                        dong.Cells[3].Value?.ToString(),
                        dong.Cells[4].Value?.ToString(),
                        dong.Cells[5].Value?.ToString()));


                }
            }
        }
        // Nạp lại các dòng đã lưu trong file vào bảng
        private void NapAlarmTuFile()
        {
            if (!File.Exists(_fileAlarm)) return;

            string[] cacDong = File.ReadAllLines(_fileAlarm, Encoding.UTF8);
            // Bỏ dòng đầu là dòng tiêu đề
            for (int i = 1; i < cacDong.Length; i++)
            {
                string[] o = cacDong[i].Split(',');
                if (o.Length < 6) continue;
                dataGrdvAlarm.Rows.Add(o[0], o[1], o[2], o[3], o[4], o[5]);
            }
        }
        private void txtTestAlarm_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvAlarm_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGrdvAlarm.CurrentRow == null) return;
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: TimeOutInPut: {plcWordValue}");

            DataGridViewRow dong = dataGrdvAlarm.CurrentRow;

            lblGetNumberErr.Text = dong.Cells[1].Value?.ToString();
            lblGetDevice.Text = dong.Cells[2].Value?.ToString();
            lblGetTime.Text = dong.Cells[0].Value?.ToString();

            string thietBi = dataGrdvAlarm.CurrentRow.Cells[2].Value?.ToString();

            switch (thietBi)
            {
                case "Xi lanh":
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Kiểm tra xi lanh, kiểm tra van khí, kiểm tra áp suất khí đầu vào.";
                    break;

                case "Cảm biến":
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Kiểm tra cảm biến băng tải đầu vào, kiểm tra dây cảm biến, kiểm tra vị trí cảm biến.";
                    break;

                case "Servo":
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Kiểm tra servo 1, kiểm tra driver servo, kiểm tra lỗi quá tải.";
                    break;

                case "Step motor":
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Kiểm tra step motor, kiểm tra driver step, kiểm tra dây motor.";
                    break;

                case "Relay":
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Kiểm tra relay, kiểm tra cuộn relay, kiểm tra tiếp điểm relay.";
                    break;

                default:
                    lblShowInstruction.Text = "Hướng dẫn xử lý: Chưa có hướng dẫn cho thiết bị này.";
                    break;
            }
        }

        private void dataGrdvAlarm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        int plcWordValue;
        private void textTestAlarm_TextChanged(object sender, EventArgs e)
        {
            string ma = "", thietBi = "", noiDung = "", mucDo = "", trangThai = "Chưa xử lý";
            if (int.TryParse(textTestAlarm.Text, out int parsedValue))
            {
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Giá trị số là: {parsedValue}");
                plcWordValue = parsedValue;

                switch (plcWordValue)
                {
                    case 10:
                        ma = "ERR-001"; thietBi = "Xi lanh"; noiDung = "Lỗi xi lanh"; mucDo = "CRITICAL";

                        break;
                    case 20:
                        ma = "ERR-002"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-1"; mucDo = "WARNING";

                        break;
                    case 30:
                        ma = "ERR-003"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-2"; mucDo = "WARNING";
                        break;

                    case 40:
                        ma = "ERR-004"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-3"; mucDo = "WARNING";

                        break;
                    case 50:
                        ma = "ERR-005"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-4"; mucDo = "WARNING";

                        break;
                }
                dataGrdvAlarm.Rows.Add(
                                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                               ma, thietBi, noiDung, mucDo, trangThai);

                //Nếu bạn muốn tự động cuộn thanh cuộn xuống dòng mới nhất ở dưới cùng khi có cảnh báo mới, thêm ngay sau dòng
                int lastRow = dataGrdvAlarm.Rows.Count - (dataGrdvAlarm.AllowUserToAddRows ? 2 : 1);
                if (lastRow >= 0)
                {
                    dataGrdvAlarm.FirstDisplayedScrollingRowIndex = lastRow;
                }

                //dataGrdvAlarm.Rows.Insert(0,
                //                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                //               ma, thietBi, noiDung, mucDo, trangThai);
                LuuAlarmRaFile();
                UpdateErrorSummary();
            }

        }

        // Hàm này được gọi từ FormAutoMode khi có giá trị mới từ PLC
        public static List<int> HangDoiAlarm = new List<int>();

        public static void KichAlarm(int giaTri)
        {
            HangDoiAlarm.Add(giaTri);
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: ErrCode: {giaTri}");
        }

        public void ThemAlarm(int giaTri)
        {

            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: ErrCode-1: {giaTri}");

            string ma = "", thietBi = "", noiDung = "", mucDo = "", trangThai = "Chưa xử lý";
            switch (giaTri)
            {
                case 10:
                    ma = "ERR-001"; thietBi = "Xi lanh"; noiDung = "Lỗi xi lanh"; mucDo = "CRITICAL";

                    break;
                case 20:
                    ma = "ERR-002"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-1"; mucDo = "WARNING";

                    break;
                case 30:
                    ma = "ERR-003"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-2"; mucDo = "WARNING";
                    break;

                case 40:
                    ma = "ERR-004"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-3"; mucDo = "WARNING";

                    break;
                case 50:
                    ma = "ERR-005"; thietBi = "Cảm biến"; noiDung = "Cảnh báo lỗi sensor-4"; mucDo = "WARNING";

                    break;
            }
            dataGrdvAlarm.Rows.Add(
                            DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                           ma, thietBi, noiDung, mucDo, trangThai);

            //Tự động cuộn thanh cuộn xuống dòng mới nhất ở dưới cùng khi có cảnh báo mới, thêm ngay sau dòng
            int lastRow = dataGrdvAlarm.Rows.Count - (dataGrdvAlarm.AllowUserToAddRows ? 2 : 1);
            if (lastRow >= 0)
            {
                dataGrdvAlarm.FirstDisplayedScrollingRowIndex = lastRow;
            }

            //dataGrdvAlarm.Rows.Insert(0,
            //                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            //               ma, thietBi, noiDung, mucDo, trangThai);
            LuuAlarmRaFile();
            UpdateErrorSummary();

        }



        private void dataGrdvAlarm_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            string giaTri = e.Value.ToString();

            // Cột 4 = Mức độ
            if (e.ColumnIndex == 4)
            {
                if (giaTri == "CRITICAL")
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.ForeColor = Color.White;

                    e.CellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.SelectionForeColor = Color.White;
                }
                else if (giaTri == "WARNING")
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 193, 7);
                    e.CellStyle.ForeColor = Color.Black;

                    e.CellStyle.SelectionBackColor = Color.FromArgb(255, 193, 7);
                    e.CellStyle.SelectionForeColor = Color.Black;
                }
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            // Cột 5 = Trạng thái
            if (e.ColumnIndex == 5)
            {
                if (giaTri == "Chưa xử lý")
                {
                    e.CellStyle.BackColor = Color.FromArgb(173, 181, 189);
                    e.CellStyle.ForeColor = Color.Black;

                    e.CellStyle.SelectionBackColor = Color.FromArgb(173, 181, 189);
                    e.CellStyle.SelectionForeColor = Color.Black;
                }
                else if (giaTri == "Đang xử lý")
                {
                    e.CellStyle.BackColor = Color.FromArgb(11, 94, 215);
                    e.CellStyle.ForeColor = Color.White;

                    e.CellStyle.SelectionBackColor = Color.FromArgb(11, 94, 215);
                    e.CellStyle.SelectionForeColor = Color.White;
                }
                else if (giaTri == "Đã xử lý")
                {
                    e.CellStyle.BackColor = Color.FromArgb(40, 167, 69);
                    e.CellStyle.ForeColor = Color.White;

                    e.CellStyle.SelectionBackColor = Color.FromArgb(40, 167, 69);
                    e.CellStyle.SelectionForeColor = Color.White;
                }
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
        }

        private void buttonXacNhan_Click(object sender, EventArgs e)
        {

            if (dataGrdvAlarm.CurrentRow == null) return;

            string trangThai = dataGrdvAlarm.CurrentRow.Cells[5].Value?.ToString();

            // Đã xử lý rồi thì bấm Xác nhận không có tác dụng nữa
            if (trangThai == "Đã xử lý") return;

            // Đang xử lý rồi thì bấm Xác nhận cũng không có tác dụng nữa
            if (trangThai == "Đang xử lý") return;

            // Chỉ khi đang là "Chưa xử lý" thì mới đổi thành "Đang xử lý"
            if (trangThai == "Chưa xử lý")
            {
                dataGrdvAlarm.CurrentRow.Cells[5].Value = "Đang xử lý";
                dataGrdvAlarm.Refresh();
            }
            LuuAlarmRaFile();
            UpdateErrorSummary();
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            if (dataGrdvAlarm.CurrentRow == null) return;

            string trangThai = dataGrdvAlarm.CurrentRow.Cells[5].Value?.ToString();

            // Chưa bấm Xác nhận, đang là "Chưa xử lý" thì bấm Đặt lại không có tác dụng
            if (trangThai != "Đang xử lý") return;

            // Chỉ khi đang là "Đang xử lý" thì mới đổi thành "Đã xử lý"
            dataGrdvAlarm.CurrentRow.Cells[5].Value = "Đã xử lý";
            dataGrdvAlarm.Refresh();
            LuuAlarmRaFile();
            UpdateErrorSummary();

        }

        private void lblma1_Click(object sender, EventArgs e)
        {

        }

        private void cmbFilterDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingFilter || cmbFilterDate.SelectedItem == null) return;

            string selectedDate = cmbFilterDate.SelectedItem.ToString();

            foreach (DataGridViewRow row in dataGrdvAlarm.Rows)
            {
                if (row.IsNewRow) continue;

                if (selectedDate == "All")
                {
                    row.Visible = true;
                }
                else
                {
                    string cellValue = row.Cells[0].Value?.ToString()?.Trim() ?? "";
                    string rowDate = cellValue.Split(' ')[0];
                    row.Visible = (rowDate == selectedDate);
                }
            }
            UpdateErrorSummary();
        }
        private bool _isLoadingFilter = false;

        private void LoadDateFilterComboBox()
        {
            _isLoadingFilter = true;
            try
            {
                var dates = new HashSet<string>();

                foreach (DataGridViewRow row in dataGrdvAlarm.Rows)
                {
                    if (row.IsNewRow) continue;

                    var cellValue = row.Cells[0].Value?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(cellValue))
                    {
                        string dateOnly = cellValue.Split(' ')[0];
                        dates.Add(dateOnly);
                    }
                }

                // Sắp xếp đúng theo ngày tháng (dd/MM/yyyy) giảm dần
                var sortedDates = dates
                    .OrderByDescending(d => DateTime.TryParseExact(
                        d, "dd/MM/yyyy", null,
                        System.Globalization.DateTimeStyles.None, out var dt) ? dt : DateTime.MinValue)
                    .ToList();

                cmbFilterDate.BeginUpdate();
                cmbFilterDate.Items.Clear();
                cmbFilterDate.Items.Add("All");
                foreach (var d in sortedDates)
                {
                    cmbFilterDate.Items.Add(d);
                }
                cmbFilterDate.EndUpdate();

                if (cmbFilterDate.Items.Count > 0)
                    cmbFilterDate.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void UpdateErrorSummary()
        {
            int criticalCountErr = 0;
            int criticalCountWarning = 0;
            int criticalCountProcessing = 0;
            int criticalCountProcessed = 0;


            foreach (DataGridViewRow row in dataGrdvAlarm.Rows)
            {
                if (row.IsNewRow || !row.Visible) continue;

                // Cột "Mức độ" (nếu tên cột của bạn khác, đổi "colMucDo" hoặc chỉ số cột cho đúng)
                string mucDo = row.Cells[4].Value?.ToString()?.Trim();
                if (string.Equals(mucDo, "CRITICAL", StringComparison.OrdinalIgnoreCase))
                {
                    criticalCountErr++;
                }
                string warning = row.Cells[4].Value?.ToString()?.Trim();
                if (string.Equals(warning, "WARNING", StringComparison.OrdinalIgnoreCase))
                {
                    criticalCountWarning++;
                }
                string processing = row.Cells[5].Value?.ToString()?.Trim();
                if (string.Equals(processing, "Đang xử lý", StringComparison.OrdinalIgnoreCase))
                {
                    criticalCountProcessing++;
                }
                string processed = row.Cells[5].Value?.ToString()?.Trim();

                if (string.Equals(processed, "Đã xử lý", StringComparison.OrdinalIgnoreCase))
                {
                    criticalCountProcessed++;
                }

            }

            lblSumERR.Text = criticalCountErr.ToString();
            lblWarningErr.Text = criticalCountWarning.ToString();
            lblProcessing.Text = criticalCountProcessing.ToString();
            lblProcessed.Text = criticalCountProcessed.ToString();
        }
    }

}
