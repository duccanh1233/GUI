using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation.Forms
{
    public partial class FormManualMode : Form
    {
        public FormManualMode()
        {
            InitializeComponent();
        }

        private void FormManualMode_Load(object sender, EventArgs e)
        {
            roundedBtnStation1.PerformClick();

        }

        private void panelStationMain_Paint(object sender, PaintEventArgs e)
        {

        }
        private Form activeStationForm = null;

        private void OpenStationForm(Form childForm, object sender)
        {
            if (sender is Button btn)
                ActivateStationButton(btn);

            if (activeStationForm != null)
                activeStationForm.Close();

            activeStationForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            this.panelStationMain.Controls.Add(childForm);
            this.panelStationMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnStation1_Click(object sender, EventArgs e)
        {

        }

        private void btnStation2_Click(object sender, EventArgs e)
        {

        }

        private void btnStation3_Click(object sender, EventArgs e)
        {

        }

        private void btnStation4_Click(object sender, EventArgs e)
        {
        }

        private void btnStation5_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // 4 điểm của hình chéo màu đậm bên trái
            // 320 là chiều rộng của phần Manual Mode, bạn đổi số này nếu muốn phần chéo dài hay ngắn hơn
            Point[] diemCheo = new Point[]
            {
        new Point(0, 0),
        new Point(320, 0),
        new Point(280, tableLayoutPanel2.Height),
        new Point(0, tableLayoutPanel2.Height)
            };

            // Tô màu đậm cho hình chéo đó
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(63, 90, 140)))
            {
                e.Graphics.FillPolygon(brush, diemCheo);
            }
        }
        private void ActivateStationButton(Button btnChon)
        {
            Button[] cacNut = { roundedBtnStation1, roundedBtnStation2, roundedBtnStation3, roundedBtnStation4, roundedBtnStation5 };
            foreach (Button btn in cacNut)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(63, 90, 140);
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            }

            // Nút đang chọn dùng đúng màu header MainForm
            btnChon.BackColor = Color.FromArgb(90, 120, 187);
            btnChon.ForeColor = Color.White;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            OpenStationForm(new FormStation1(), sender);

        }

        private void roundedBtnStation2_Click(object sender, EventArgs e)
        {
            OpenStationForm(new FormStation2(), sender);

        }

        private void roundedBtnStation3_Click(object sender, EventArgs e)
        {
            OpenStationForm(new FormStation3(), sender);

        }

        private void roundedBtnStation4_Click(object sender, EventArgs e)
        {
            OpenStationForm(new FormStation4(), sender);

        }

        private void roundedBtnStation5_Click(object sender, EventArgs e)
        {
            OpenStationForm(new FormStation5(), sender);

        }
    }
}
