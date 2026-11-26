using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentation
{
    public partial class FormStation1 : Form
    {
        public FormStation1()
        {
            InitializeComponent();
        }

        private void FormStation1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            if (CtrlConnectPLC == true)
            {
                ReadWirte_FormSetting_Async();
            }
        }



        private async void ReadWirte_FormSetting_Async()
        {
            await Task.Run(async () =>
            {
                bool? lastValueSsHomeCld1 = null;
                bool? lastValueSsHomeCld2 = null;
                bool? lastValueSsHomeCld3 = null;
                bool? lastValueSsHomeCld4 = null;
                bool? lastValueSsHomeCld5 = null;
                bool? lastValueSsHomeCld6 = null;

                bool? lastValueSsWorkCld1 = null;
                bool? lastValueSsWorkCld2 = null;
                bool? lastValueSsWorkCld3 = null;
                bool? lastValueSsWorkCld4 = null;
                bool? lastValueSsWorkCld5 = null;
                bool? lastValueSsWorkCld6 = null;





                while (true)
                {
                    bool? valueStatusSsHomeCld1 = await ReadPLC.ReadBitAsync("X0");
                    bool? valueStatusSsHomeCld2 = await ReadPLC.ReadBitAsync("X2");
                    bool? valueStatusSsHomeCld3 = await ReadPLC.ReadBitAsync("X4");
                    bool? valueStatusSsHomeCld4 = await ReadPLC.ReadBitAsync("X6");
                    bool? valueStatusSsHomeCld5 = await ReadPLC.ReadBitAsync("X8");
                    bool? valueStatusSsHomeCld6 = await ReadPLC.ReadBitAsync("X10");

                    bool? valueStatusSsWorkCld1 = await ReadPLC.ReadBitAsync("X1");
                    bool? valueStatusSsWorkCld2 = await ReadPLC.ReadBitAsync("X3");
                    bool? valueStatusSsWorkCld3 = await ReadPLC.ReadBitAsync("X5");
                    bool? valueStatusSsWorkCld4 = await ReadPLC.ReadBitAsync("X7");
                    bool? valueStatusSsWorkCld5 = await ReadPLC.ReadBitAsync("X9");
                    bool? valueStatusSsWorkCld6 = await ReadPLC.ReadBitAsync("X11");





                    if (valueStatusSsHomeCld1 != lastValueSsHomeCld1 || valueStatusSsHomeCld2 != lastValueSsHomeCld2 || valueStatusSsHomeCld3 != lastValueSsHomeCld3
                        || valueStatusSsHomeCld4 != lastValueSsHomeCld4 || valueStatusSsHomeCld5 != lastValueSsHomeCld5 || valueStatusSsHomeCld6 != lastValueSsHomeCld6
                        || valueStatusSsWorkCld1 != lastValueSsWorkCld1 || valueStatusSsWorkCld2 != lastValueSsWorkCld2 || valueStatusSsWorkCld3 != lastValueSsWorkCld3
                        || valueStatusSsWorkCld4 != lastValueSsWorkCld4 || valueStatusSsWorkCld5 != lastValueSsWorkCld5 || valueStatusSsWorkCld6 != lastValueSsWorkCld6)
                    {
                        lastValueSsHomeCld1 = valueStatusSsHomeCld1;
                        lastValueSsHomeCld2 = valueStatusSsHomeCld2;
                        lastValueSsHomeCld3 = valueStatusSsHomeCld3;
                        lastValueSsHomeCld4 = valueStatusSsHomeCld4;
                        lastValueSsHomeCld5 = valueStatusSsHomeCld5;
                        lastValueSsHomeCld6 = valueStatusSsHomeCld6;

                        lastValueSsWorkCld1 = valueStatusSsWorkCld1;
                        lastValueSsWorkCld2 = valueStatusSsWorkCld2;
                        lastValueSsWorkCld3 = valueStatusSsWorkCld3;
                        lastValueSsWorkCld4 = valueStatusSsWorkCld4;
                        lastValueSsWorkCld5 = valueStatusSsWorkCld5;
                        lastValueSsWorkCld6 = valueStatusSsWorkCld6;
                        System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Status Ss Home Cld1: {valueStatusSsHomeCld1}, Ss Home Cld2: {valueStatusSsHomeCld2}, Ss Home Cld3: {valueStatusSsHomeCld3}, Ss Home Cld4: {valueStatusSsHomeCld4}");

                        if (!this.IsDisposed && this.IsHandleCreated)
                        {

                            this.Invoke(new Action(() =>
                            {
                                panelSsHome1.BackColor = valueStatusSsHomeCld1 == false ? Color.Silver : Color.Green;
                                panelSsHome2.BackColor = valueStatusSsHomeCld2 == false ? Color.Silver : Color.Green;
                                panelSsHome3.BackColor = valueStatusSsHomeCld3 == false ? Color.Silver : Color.Green;
                                panelSsHome4.BackColor = valueStatusSsHomeCld4 == false ? Color.Silver : Color.Green;
                                panelSsHome5.BackColor = valueStatusSsHomeCld5 == false ? Color.Silver : Color.Green;
                                panelSsHome6.BackColor = valueStatusSsHomeCld6 == false ? Color.Silver : Color.Green;

                                panelSsWork2.BackColor = valueStatusSsWorkCld1 == false ? Color.Silver : Color.Green;
                                panelSsWork2.BackColor = valueStatusSsWorkCld2 == false ? Color.Silver : Color.Green;
                                panelSsWork3.BackColor = valueStatusSsWorkCld3 == false ? Color.Silver : Color.Green;
                                panelSsWork4.BackColor = valueStatusSsWorkCld4 == false ? Color.Silver : Color.Green;
                                panelSsWork5.BackColor = valueStatusSsWorkCld5 == false ? Color.Silver : Color.Green;
                                panelSsWork6.BackColor = valueStatusSsWorkCld6 == false ? Color.Silver : Color.Green;


                            }));
                        }
                    }


                    await Task.Delay(500);
                }

            });
        }



        private void FormStation1_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Timer stopped FormStation1");

            timer1.Stop();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(Color.FromArgb(15, 42, 68), 2))
            {
                pen.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(6, 6);
                e.Graphics.DrawLines(pen, new Point[]
                {
        new Point(10, 10),
        new Point(100, 10),
        new Point(100, 100)
                });
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnCldHome1_Click(object sender, EventArgs e)
        {
            CapNhatNutCyl1(true);
        }
        private void CapNhatNutCyl1(bool dangThu)
        {

        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {

        }

        private void panelReady_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome1.Width, panelSsHome1.Height);
            panelSsHome1.Region = new Region(path);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork1.Width, panelSsWork1.Height);
            panelSsWork1.Region = new Region(path);
        }
        // nếu đặt trong hàm này thì khi resize form, các panel sẽ không còn hình tròn nữa, vì vậy mình đặt trong hàm Paint
        private void panelSsHome_Resize(object sender, EventArgs e)
        {
            //System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            //path.AddEllipse(0, 0, panelSsHome.Width, panelSsHome.Height);
            //panelSsHome.Region = new Region(path);

        }

        private void panel4_Resize(object sender, EventArgs e)
        {
            //System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            //path.AddEllipse(0, 0, panel4.Width, panel4.Height);
            //panel4.Region = new Region(path);

        }

        private void rbtnCld1Home_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
        bool CtrlConnectPLC = false;

        private async void timer1_Tick(object sender, EventArgs e)
        {
            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            try
            {
                if (CtrlConnectPLC == true)
                {


                    bool? valueStatuslblStatusCld1Home = await ReadPLC.ReadBitAsync("Y0");
                    bool? valueStatuslblStatusCld2Home = await ReadPLC.ReadBitAsync("Y2");
                    bool? valueStatuslblStatusCld3Home = await ReadPLC.ReadBitAsync("Y4");
                    bool? valueStatuslblStatusCld4Home = await ReadPLC.ReadBitAsync("Y6");
                    bool? valueStatuslblStatusCld5Home = await ReadPLC.ReadBitAsync("Y10");
                    bool? valueStatuslblStatusCld6Home = await ReadPLC.ReadBitAsync("Y12");


                    bool? valueStatuslblStatusCld1Work = await ReadPLC.ReadBitAsync("Y1");
                    bool? valueStatuslblStatusCld2Work = await ReadPLC.ReadBitAsync("Y3");
                    bool? valueStatuslblStatusCld3Work = await ReadPLC.ReadBitAsync("Y5");
                    bool? valueStatuslblStatusCld4Work = await ReadPLC.ReadBitAsync("Y7");
                    bool? valueStatuslblStatusCld5Work = await ReadPLC.ReadBitAsync("Y11");
                    bool? valueStatuslblStatusCld6Work = await ReadPLC.ReadBitAsync("Y13");


                    lblStatusCld1.Text = valueStatuslblStatusCld1Home == true ? "HOME" : valueStatuslblStatusCld1Work == true ? "WORK" : "OFF";
                    lblStatusCld2.Text = valueStatuslblStatusCld2Home == true ? "HOME" : valueStatuslblStatusCld2Work == true ? "WORK" : "OFF";
                    lblStatusCld3.Text = valueStatuslblStatusCld3Home == true ? "HOME" : valueStatuslblStatusCld3Work == true ? "WORK" : "OFF";
                    lblStatusCld4.Text = valueStatuslblStatusCld4Home == true ? "HOME" : valueStatuslblStatusCld4Work == true ? "WORK" : "OFF";
                    lblStatusCld5.Text = valueStatuslblStatusCld5Home == true ? "HOME" : valueStatuslblStatusCld5Work == true ? "WORK" : "OFF";
                    lblStatusCld6.Text = valueStatuslblStatusCld6Home == true ? "HOME" : valueStatuslblStatusCld6Work == true ? "WORK" : "OFF";

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Lỗi ngoại lệ kết nối: {ex.Message}");
            }
        }

        private void panelSsHome2_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome2.Width, panelSsHome2.Height);
            panelSsHome2.Region = new Region(path);
        }

        private void panelSsWork2_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork2.Width, panelSsWork2.Height);
            panelSsWork2.Region = new Region(path);
        }

        private void panelSsHome3_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome3.Width, panelSsHome3.Height);
            panelSsHome3.Region = new Region(path);
        }

        private void panelSsWork3_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork3.Width, panelSsWork3.Height);
            panelSsWork3.Region = new Region(path);
        }

        private void panelSsHome4_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome4.Width, panelSsHome4.Height);
            panelSsHome4.Region = new Region(path);
        }

        private void panelSsWork4_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork4.Width, panelSsWork4.Height);
            panelSsWork4.Region = new Region(path);
        }

        private void panelSsHome5_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome5.Width, panelSsHome5.Height);
            panelSsHome5.Region = new Region(path);
        }

        private void panel21_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSsWork5_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork5.Width, panelSsWork5.Height);
            panelSsWork5.Region = new Region(path);
        }

        private void panelSsHome6_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsWork6.Width, panelSsWork6.Height);
            panelSsWork6.Region = new Region(path);
        }

        private void panelSsWork6_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panelSsHome6.Width, panelSsHome6.Height);
            panelSsHome6.Region = new Region(path);
        }

        private void btnCldHome1_Click_1(object sender, EventArgs e)
        {
            lblStatusCld1.Text = "HOME";
            lblStatusCld1.Invalidate();
        }

        private void btnCldWork1_Click(object sender, EventArgs e)
        {
            lblStatusCld1.Text = "WORK";
            lblStatusCld1.Invalidate();
        }

        private void btnCldHome2_Click(object sender, EventArgs e)
        {
            lblStatusCld2.Text = "HOME";
            lblStatusCld2.Invalidate();
        }

        private void btnCldWork2_Click(object sender, EventArgs e)
        {
            lblStatusCld2.Text = "WORK";
            lblStatusCld2.Invalidate();
        }

        private void btnCldHome3_Click(object sender, EventArgs e)
        {
            lblStatusCld3.Text = "HOME";
            lblStatusCld3.Invalidate();
        }

        private void btnCldWork3_Click(object sender, EventArgs e)
        {
            lblStatusCld3.Text = "WORK";
            lblStatusCld3.Invalidate();
        }

        private void btnCldHome4_Click(object sender, EventArgs e)
        {
            lblStatusCld4.Text = "HOME";
            lblStatusCld4.Invalidate();
        }

        private void btnCldWork4_Click(object sender, EventArgs e)
        {
            lblStatusCld4.Text = "WORK";
            lblStatusCld4.Invalidate();
        }

        private void btnCldHome5_Click(object sender, EventArgs e)
        {
            lblStatusCld5.Text = "HOME";
            lblStatusCld5.Invalidate();
        }

        private void btnCldWork5_Click(object sender, EventArgs e)
        {
            lblStatusCld5.Text = "WORK";
            lblStatusCld5.Invalidate();
        }

        private void btnCldHome6_Click(object sender, EventArgs e)
        {
            lblStatusCld6.Text = "HOME";
            lblStatusCld6.Invalidate();
        }

        private void btnCldWork6_Click(object sender, EventArgs e)
        {
            lblStatusCld6.Text = "WORK";
            lblStatusCld6.Invalidate();
        }
    }
}
