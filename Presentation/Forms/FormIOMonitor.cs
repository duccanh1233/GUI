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
    public partial class FormIOMonitor : Form
    {
        public FormIOMonitor()
        {
            InitializeComponent();
            this.FormClosing += FormIOMonitor_FormClosing;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormIOMonitor_Load(object sender, EventArgs e)
        {
            timer1.Start();
            btnChangePlcBrand();

        }
        private void FormIOMonitor_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Timer stopped IO MONITOR");

            timer1.Stop();
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        bool CtrlConnectPLC = false;


        private async void timer1_Tick(object sender, EventArgs e)
        {
            CtrlConnectPLC = PLCConnect.Instance.IsConnected;
            //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: CtrlConnectPLC-1: {CtrlConnectPLC}");
            try
            {
                if (CtrlConnectPLC == true)
                {
                    //System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: CtrlConnectPLC: {CtrlConnectPLC}");

                    //bool? I00Status = await ReadPLC.ReadBitAsync("I0.0");
                    //txtI00.BackColor = (I00Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI00.Text = (I00Status == true) ? "ON" : "OFF";

                    //bool? I01Status = await ReadPLC.ReadBitAsync("I0.1");
                    //txtI01.BackColor = (I01Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI01.Text = (I01Status == true) ? "ON" : "OFF";

                    //bool? I02Status = await ReadPLC.ReadBitAsync("I0.2");
                    //txtI02.BackColor = (I02Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI02.Text = (I02Status == true) ? "ON" : "OFF";


                    //===== DI - Byte I0 =====
                    //bool? I00Status = await ReadPLC.ReadBitAsync("I0.0");
                    //txtI00.BackColor = (I00Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI00.Text = (I00Status == true) ? "ON" : "OFF";

                    //bool? I01Status = await ReadPLC.ReadBitAsync("I0.1");
                    //txtI01.BackColor = (I01Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI01.Text = (I01Status == true) ? "ON" : "OFF";

                    //bool? I02Status = await ReadPLC.ReadBitAsync("I0.2");
                    //txtI02.BackColor = (I02Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI02.Text = (I02Status == true) ? "ON" : "OFF";

                    //bool? I03Status = await ReadPLC.ReadBitAsync("I0.3");
                    //txtI03.BackColor = (I03Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI03.Text = (I03Status == true) ? "ON" : "OFF";

                    //bool? I04Status = await ReadPLC.ReadBitAsync("I0.4");
                    //txtI04.BackColor = (I04Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI04.Text = (I04Status == true) ? "ON" : "OFF";

                    //bool? I05Status = await ReadPLC.ReadBitAsync("I0.5");
                    //txtI05.BackColor = (I05Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI05.Text = (I05Status == true) ? "ON" : "OFF";

                    //bool? I06Status = await ReadPLC.ReadBitAsync("I0.6");
                    //txtI06.BackColor = (I06Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI06.Text = (I06Status == true) ? "ON" : "OFF";

                    //bool? I07Status = await ReadPLC.ReadBitAsync("I0.7");
                    //txtI07.BackColor = (I07Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI07.Text = (I07Status == true) ? "ON" : "OFF";

                    //// ===== DI - Byte I1 =====
                    //bool? I10Status = await ReadPLC.ReadBitAsync("I1.0");
                    //txtI10.BackColor = (I10Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI10.Text = (I10Status == true) ? "ON" : "OFF";

                    //bool? I11Status = await ReadPLC.ReadBitAsync("I1.1");
                    //txtI11.BackColor = (I11Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI11.Text = (I11Status == true) ? "ON" : "OFF";

                    //bool? I12Status = await ReadPLC.ReadBitAsync("I1.2");
                    //txtI12.BackColor = (I12Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI12.Text = (I12Status == true) ? "ON" : "OFF";

                    //bool? I13Status = await ReadPLC.ReadBitAsync("I1.3");
                    //txtI13.BackColor = (I13Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI13.Text = (I13Status == true) ? "ON" : "OFF";

                    //bool? I14Status = await ReadPLC.ReadBitAsync("I1.4");
                    //txtI14.BackColor = (I14Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI14.Text = (I14Status == true) ? "ON" : "OFF";

                    //bool? I15Status = await ReadPLC.ReadBitAsync("I1.5");
                    //txtI15.BackColor = (I15Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI15.Text = (I15Status == true) ? "ON" : "OFF";

                    //bool? I16Status = await ReadPLC.ReadBitAsync("I1.6");
                    //txtI16.BackColor = (I16Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI16.Text = (I16Status == true) ? "ON" : "OFF";

                    //bool? I17Status = await ReadPLC.ReadBitAsync("I1.7");
                    //txtI17.BackColor = (I17Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI17.Text = (I17Status == true) ? "ON" : "OFF";

                    //// ===== DI - Byte I2 =====
                    //bool? I20Status = await ReadPLC.ReadBitAsync("I2.0");
                    //txtI20.BackColor = (I20Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI20.Text = (I20Status == true) ? "ON" : "OFF";

                    //bool? I21Status = await ReadPLC.ReadBitAsync("I2.1");
                    //txtI21.BackColor = (I21Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI21.Text = (I21Status == true) ? "ON" : "OFF";

                    //bool? I22Status = await ReadPLC.ReadBitAsync("I2.2");
                    //txtI22.BackColor = (I22Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI22.Text = (I22Status == true) ? "ON" : "OFF";

                    //bool? I23Status = await ReadPLC.ReadBitAsync("I2.3");
                    //txtI23.BackColor = (I23Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI23.Text = (I23Status == true) ? "ON" : "OFF";

                    //bool? I24Status = await ReadPLC.ReadBitAsync("I2.4");
                    //txtI24.BackColor = (I24Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI24.Text = (I24Status == true) ? "ON" : "OFF";

                    //bool? I25Status = await ReadPLC.ReadBitAsync("I2.5");
                    //txtI25.BackColor = (I25Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI25.Text = (I25Status == true) ? "ON" : "OFF";

                    //bool? I26Status = await ReadPLC.ReadBitAsync("I2.6");
                    //txtI26.BackColor = (I26Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI26.Text = (I26Status == true) ? "ON" : "OFF";

                    //bool? I27Status = await ReadPLC.ReadBitAsync("I2.7");
                    //txtI27.BackColor = (I27Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI27.Text = (I27Status == true) ? "ON" : "OFF";

                    //// ===== DI - Byte I3 =====
                    //bool? I30Status = await ReadPLC.ReadBitAsync("I3.0");
                    //txtI30.BackColor = (I30Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI30.Text = (I30Status == true) ? "ON" : "OFF";

                    //bool? I31Status = await ReadPLC.ReadBitAsync("I3.1");
                    //txtI31.BackColor = (I31Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI31.Text = (I31Status == true) ? "ON" : "OFF";

                    //bool? I32Status = await ReadPLC.ReadBitAsync("I3.2");
                    //txtI32.BackColor = (I32Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI32.Text = (I32Status == true) ? "ON" : "OFF";

                    //bool? I33Status = await ReadPLC.ReadBitAsync("I3.3");
                    //txtI33.BackColor = (I33Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI33.Text = (I33Status == true) ? "ON" : "OFF";

                    //bool? I34Status = await ReadPLC.ReadBitAsync("I3.4");
                    //txtI34.BackColor = (I34Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI34.Text = (I34Status == true) ? "ON" : "OFF";

                    //bool? I35Status = await ReadPLC.ReadBitAsync("I3.5");
                    //txtI35.BackColor = (I35Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI35.Text = (I35Status == true) ? "ON" : "OFF";

                    //bool? I36Status = await ReadPLC.ReadBitAsync("I3.6");
                    //txtI36.BackColor = (I36Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI36.Text = (I36Status == true) ? "ON" : "OFF";

                    //bool? I37Status = await ReadPLC.ReadBitAsync("I3.7");
                    //txtI37.BackColor = (I37Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtI37.Text = (I37Status == true) ? "ON" : "OFF";

                    //// ===== DO - Byte Q0 =====
                    //bool? Q00Status = await ReadPLC.ReadBitAsync("Q0.0");
                    //txtQ00.BackColor = (Q00Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ00.Text = (Q00Status == true) ? "ON" : "OFF";

                    //bool? Q01Status = await ReadPLC.ReadBitAsync("Q0.1");
                    //txtQ01.BackColor = (Q01Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ01.Text = (Q01Status == true) ? "ON" : "OFF";

                    //bool? Q02Status = await ReadPLC.ReadBitAsync("Q0.2");
                    //txtQ02.BackColor = (Q02Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ02.Text = (Q02Status == true) ? "ON" : "OFF";

                    //bool? Q03Status = await ReadPLC.ReadBitAsync("Q0.3");
                    //txtQ03.BackColor = (Q03Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ03.Text = (Q03Status == true) ? "ON" : "OFF";

                    //bool? Q04Status = await ReadPLC.ReadBitAsync("Q0.4");
                    //txtQ04.BackColor = (Q04Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ04.Text = (Q04Status == true) ? "ON" : "OFF";

                    //bool? Q05Status = await ReadPLC.ReadBitAsync("Q0.5");
                    //txtQ05.BackColor = (Q05Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ05.Text = (Q05Status == true) ? "ON" : "OFF";

                    //bool? Q06Status = await ReadPLC.ReadBitAsync("Q0.6");
                    //txtQ06.BackColor = (Q06Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ06.Text = (Q06Status == true) ? "ON" : "OFF";

                    //bool? Q07Status = await ReadPLC.ReadBitAsync("Q0.7");
                    //txtQ07.BackColor = (Q07Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ07.Text = (Q07Status == true) ? "ON" : "OFF";

                    //// ===== DO - Byte Q1 =====
                    //bool? Q10Status = await ReadPLC.ReadBitAsync("Q1.0");
                    //txtQ10.BackColor = (Q10Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ10.Text = (Q10Status == true) ? "ON" : "OFF";

                    //bool? Q11Status = await ReadPLC.ReadBitAsync("Q1.1");
                    //txtQ11.BackColor = (Q11Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ11.Text = (Q11Status == true) ? "ON" : "OFF";

                    //bool? Q12Status = await ReadPLC.ReadBitAsync("Q1.2");
                    //txtQ12.BackColor = (Q12Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ12.Text = (Q12Status == true) ? "ON" : "OFF";

                    //bool? Q13Status = await ReadPLC.ReadBitAsync("Q1.3");
                    //txtQ13.BackColor = (Q13Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ13.Text = (Q13Status == true) ? "ON" : "OFF";

                    //bool? Q14Status = await ReadPLC.ReadBitAsync("Q1.4");
                    //txtQ14.BackColor = (Q14Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ14.Text = (Q14Status == true) ? "ON" : "OFF";

                    //bool? Q15Status = await ReadPLC.ReadBitAsync("Q1.5");
                    //txtQ15.BackColor = (Q15Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ15.Text = (Q15Status == true) ? "ON" : "OFF";

                    //bool? Q16Status = await ReadPLC.ReadBitAsync("Q1.6");
                    //txtQ16.BackColor = (Q16Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ16.Text = (Q16Status == true) ? "ON" : "OFF";

                    //bool? Q17Status = await ReadPLC.ReadBitAsync("Q1.7");
                    //txtQ17.BackColor = (Q17Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ17.Text = (Q17Status == true) ? "ON" : "OFF";

                    //// ===== DO - Byte Q2 =====
                    //bool? Q20Status = await ReadPLC.ReadBitAsync("Q2.0");
                    //txtQ20.BackColor = (Q20Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ20.Text = (Q20Status == true) ? "ON" : "OFF";

                    //bool? Q21Status = await ReadPLC.ReadBitAsync("Q2.1");
                    //txtQ21.BackColor = (Q21Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ21.Text = (Q21Status == true) ? "ON" : "OFF";

                    //bool? Q22Status = await ReadPLC.ReadBitAsync("Q2.2");
                    //txtQ22.BackColor = (Q22Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ22.Text = (Q22Status == true) ? "ON" : "OFF";

                    //bool? Q23Status = await ReadPLC.ReadBitAsync("Q2.3");
                    //txtQ23.BackColor = (Q23Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ23.Text = (Q23Status == true) ? "ON" : "OFF";

                    //bool? Q24Status = await ReadPLC.ReadBitAsync("Q2.4");
                    //txtQ24.BackColor = (Q24Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ24.Text = (Q24Status == true) ? "ON" : "OFF";

                    //bool? Q25Status = await ReadPLC.ReadBitAsync("Q2.5");
                    //txtQ25.BackColor = (Q25Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ25.Text = (Q25Status == true) ? "ON" : "OFF";

                    //bool? Q26Status = await ReadPLC.ReadBitAsync("Q2.6");
                    //txtQ26.BackColor = (Q26Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ26.Text = (Q26Status == true) ? "ON" : "OFF";

                    //bool? Q27Status = await ReadPLC.ReadBitAsync("Q2.7");
                    //txtQ27.BackColor = (Q27Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ27.Text = (Q27Status == true) ? "ON" : "OFF";

                    //// ===== DO - Byte Q3 =====
                    //bool? Q30Status = await ReadPLC.ReadBitAsync("Q3.0");
                    //txtQ30.BackColor = (Q30Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ30.Text = (Q30Status == true) ? "ON" : "OFF";

                    //bool? Q31Status = await ReadPLC.ReadBitAsync("Q3.1");
                    //txtQ31.BackColor = (Q31Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ31.Text = (Q31Status == true) ? "ON" : "OFF";

                    //bool? Q32Status = await ReadPLC.ReadBitAsync("Q3.2");
                    //txtQ32.BackColor = (Q32Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ32.Text = (Q32Status == true) ? "ON" : "OFF";

                    //bool? Q33Status = await ReadPLC.ReadBitAsync("Q3.3");
                    //txtQ33.BackColor = (Q33Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ33.Text = (Q33Status == true) ? "ON" : "OFF";

                    //bool? Q34Status = await ReadPLC.ReadBitAsync("Q3.4");
                    //txtQ34.BackColor = (Q34Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ34.Text = (Q34Status == true) ? "ON" : "OFF";

                    //bool? Q35Status = await ReadPLC.ReadBitAsync("Q3.5");
                    //txtQ35.BackColor = (Q35Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ35.Text = (Q35Status == true) ? "ON" : "OFF";

                    //bool? Q36Status = await ReadPLC.ReadBitAsync("Q3.6");
                    //txtQ36.BackColor = (Q36Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ36.Text = (Q36Status == true) ? "ON" : "OFF";

                    //bool? Q37Status = await ReadPLC.ReadBitAsync("Q3.7");
                    //txtQ37.BackColor = (Q37Status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //txtQ37.Text = (Q37Status == true) ? "ON" : "OFF";


                    int demInputOn = 0;
                    int demOutputOn = 0;


                    //Siemens;
                    //// Quét các cổng Input từ I0.0 đến I3.7
                    //for (int byteIdx = 0; byteIdx <= 3; byteIdx++)
                    //{
                    //    for (int bitIdx = 0; bitIdx < 8; bitIdx++)
                    //    {
                    //        string address = $"I{byteIdx}.{bitIdx}";
                    //        bool? status = await ReadPLC.ReadBitAsync(address);
                    //        if (status == true) demInputOn++;
                    //        // Tìm TextBox tương ứng trên giao diện (quy ước tên: txtI00, txtI01... txtI37)
                    //        Control[] matches = this.Controls.Find($"txtI{byteIdx}{bitIdx}", true);
                    //        if (matches.Length > 0 && matches[0] is TextBox txt)
                    //        {
                    //            txt.BackColor = (status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //            txt.Text = (status == true) ? "ON" : "OFF";
                    //        }
                    //    }
                    //}

                    ////// Quét các cổng Input từ Q0.0 đến Q3.7

                    //for (int byteIdx = 0; byteIdx <= 3; byteIdx++)
                    //{
                    //    for (int bitIdx = 0; bitIdx < 8; bitIdx++)
                    //    {
                    //        string address = $"Q{byteIdx}.{bitIdx}";
                    //        bool? status = await ReadPLC.ReadBitAsync(address);

                    //        if (status == true) demOutputOn++;
                    //        Control[] matches = this.Controls.Find($"txtQ{byteIdx}{bitIdx}", true);

                    //        if (matches.Length > 0 && matches[0] is TextBox txt)
                    //        {
                    //            txt.BackColor = (status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                    //            txt.Text = (status == true) ? "ON" : "OFF";
                    //        }
                    //    }
                    //}

                    //Mitsubishi;
                    for (int byteIdx = 0; byteIdx <= 32; byteIdx++)
                    {
                        string address = $"X{byteIdx}";
                        bool? status = await ReadPLC.ReadBitAsync(address);
                        if (status == true) demInputOn++;
                        Control[] matches = this.Controls.Find($"txtI{byteIdx}", true);
                        if (matches.Length > 0 && matches[0] is TextBox txt)
                        {
                            txt.BackColor = (status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                            txt.Text = (status == true) ? "ON" : "OFF";
                        }
                    }

                    for (int i = 0; i <= 32; i++)
                    {
                        string address = $"Y{i}";
                        bool? status = await ReadPLC.ReadBitAsync(address);

                        if (status == true) demOutputOn++;
                        Control[] matches = this.Controls.Find($"txtQ{i}", true);

                        if (matches.Length > 0 && matches[0] is TextBox txt)
                        {
                            txt.BackColor = (status == true) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(173, 181, 189);
                            txt.Text = (status == true) ? "ON" : "OFF";
                        }
                    }

                    lblINPUTOn.Text = demInputOn.ToString();
                    lblINPUTOff.Text = (32 - demInputOn).ToString();
                    lblOUTPUTOn.Text = demOutputOn.ToString();
                    lblOUTPUTOff.Text = (32 - demOutputOn).ToString();

                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"---> [DEBUG]: Lỗi ngoại lệ kết nối: {ex.Message}");
            }
        }

        public enum PlcBrand
        {
            Siemens,
            Mitsubishi
        }

        private void btnChangePlcBrand()
        {
            UpdatePlcInterface(PlcBrand.Mitsubishi);
            //UpdatePlcInterface(PlcBrand.Siemens);
        }

        private PlcBrand currentPlc = PlcBrand.Siemens;

        // Hàm chuyển đổi giao diện khi đổi loại PLC
        private void UpdatePlcInterface(PlcBrand selectedPlc)
        {
            currentPlc = selectedPlc;

            // Tổng số lượng điểm I/O trên giao diện của bạn (giả sử là 32 điểm Input và 32 điểm Output)
            int totalInputs = 32;
            int totalOutputs = 32;

            // 1. Cập nhật nhãn TÍN HIỆU ĐẦU VÀO (DI)
            for (int i = 0; i < totalInputs; i++)
            {
                int byteIndex = i / 8; // Ví dụ: 0 đến 7 thuộc byte 0, 8 đến 15 thuộc byte 1...
                int bitIndex = i % 8;

                string newAddress = "";
                if (currentPlc == PlcBrand.Siemens)
                {
                    // Siemens: I0.0, I0.1 ... I1.0
                    newAddress = $"I{byteIndex}.{bitIndex}";
                }
                else
                {
                    // Mitsubishi: X0, X1, X2... (tính theo số tuyệt đối hoặc hệ 8 tùy dòng FX)
                    int absoluteIndex = (byteIndex * 8) + bitIndex;
                    newAddress = $"X{absoluteIndex}";
                }

                // Tìm Label tương ứng trên giao diện và gán lại Text
                Label lbl = this.Controls.Find($"lbl{i}", true).FirstOrDefault() as Label;
                if (lbl != null)
                {
                    lbl.Text = newAddress;
                }
            }

            // 2. Cập nhật nhãn TÍN HIỆU ĐẦU RA (DO)
            for (int i = 0; i < totalOutputs; i++)
            {
                int byteIndex = i / 8;
                int bitIndex = i % 8;

                string newAddress = "";
                if (currentPlc == PlcBrand.Siemens)
                {
                    // Siemens: Q0.0, Q0.1 ...
                    newAddress = $"Q{byteIndex}.{bitIndex}";
                }
                else
                {
                    // Mitsubishi: Y0, Y1, Y2...
                    int absoluteIndex = (byteIndex * 8) + bitIndex;
                    newAddress = $"Y{absoluteIndex}";
                }

                Label lbl = this.Controls.Find($"lblO{i}", true).FirstOrDefault() as Label;
                if (lbl != null)
                {
                    lbl.Text = newAddress;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
