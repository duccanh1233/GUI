
namespace Presentation.Forms
{
    partial class FormConnection
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormConnection));
            this.cbbListPLC = new System.Windows.Forms.ComboBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblStatusConnectPLC = new System.Windows.Forms.Label();
            this.buttonDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelText = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.txtD0 = new System.Windows.Forms.TextBox();
            this.txtD100 = new System.Windows.Forms.TextBox();
            this.txtFloatD200 = new System.Windows.Forms.TextBox();
            this.txtReadD10 = new System.Windows.Forms.TextBox();
            this.txtReadDworkD100 = new System.Windows.Forms.TextBox();
            this.txtReadFloadD200 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTimeConnected = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtGetPort = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtGetIpAddress = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGetDevice = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtTimeOut = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtInformationConnect = new System.Windows.Forms.Label();
            this.panelQ01 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbListPLC
            // 
            this.cbbListPLC.AllowDrop = true;
            this.cbbListPLC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbListPLC.FormattingEnabled = true;
            this.cbbListPLC.Items.AddRange(new object[] {
            resources.GetString("cbbListPLC.Items"),
            resources.GetString("cbbListPLC.Items1")});
            resources.ApplyResources(this.cbbListPLC, "cbbListPLC");
            this.cbbListPLC.Name = "cbbListPLC";
            this.cbbListPLC.SelectedIndexChanged += new System.EventHandler(this.comboBoxCPUType_SelectedIndexChanged);
            // 
            // txtPort
            // 
            resources.ApplyResources(this.txtPort, "txtPort");
            this.txtPort.Name = "txtPort";
            this.txtPort.TextChanged += new System.EventHandler(this.txtPort_TextChanged);
            // 
            // lblStatusConnectPLC
            // 
            resources.ApplyResources(this.lblStatusConnectPLC, "lblStatusConnectPLC");
            this.lblStatusConnectPLC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(215)))), ((int)(((byte)(218)))));
            this.lblStatusConnectPLC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblStatusConnectPLC.Name = "lblStatusConnectPLC";
            this.lblStatusConnectPLC.Click += new System.EventHandler(this.label2_Click);
            // 
            // buttonDisconnect
            // 
            this.buttonDisconnect.BackColor = System.Drawing.Color.White;
            this.buttonDisconnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            resources.ApplyResources(this.buttonDisconnect, "buttonDisconnect");
            this.buttonDisconnect.Name = "buttonDisconnect";
            this.buttonDisconnect.UseVisualStyleBackColor = false;
            this.buttonDisconnect.Click += new System.EventHandler(this.buttonDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnConnect, "btnConnect");
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txtIPAddress
            // 
            resources.ApplyResources(this.txtIPAddress, "txtIPAddress");
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.TextChanged += new System.EventHandler(this.txtIPAddress_TextChanged);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelText
            // 
            this.panelText.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.panelText, "panelText");
            this.panelText.Name = "panelText";
            this.panelText.Paint += new System.Windows.Forms.PaintEventHandler(this.panelText_Paint);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtD0
            // 
            resources.ApplyResources(this.txtD0, "txtD0");
            this.txtD0.Name = "txtD0";
            this.txtD0.TextChanged += new System.EventHandler(this.txtD0_TextChanged);
            // 
            // txtD100
            // 
            resources.ApplyResources(this.txtD100, "txtD100");
            this.txtD100.Name = "txtD100";
            this.txtD100.TextChanged += new System.EventHandler(this.txtD100_TextChanged);
            // 
            // txtFloatD200
            // 
            resources.ApplyResources(this.txtFloatD200, "txtFloatD200");
            this.txtFloatD200.Name = "txtFloatD200";
            this.txtFloatD200.TextChanged += new System.EventHandler(this.txtFloatD200_TextChanged);
            // 
            // txtReadD10
            // 
            resources.ApplyResources(this.txtReadD10, "txtReadD10");
            this.txtReadD10.Name = "txtReadD10";
            this.txtReadD10.TextChanged += new System.EventHandler(this.txtReadD10_TextChanged);
            // 
            // txtReadDworkD100
            // 
            resources.ApplyResources(this.txtReadDworkD100, "txtReadDworkD100");
            this.txtReadDworkD100.Name = "txtReadDworkD100";
            // 
            // txtReadFloadD200
            // 
            resources.ApplyResources(this.txtReadFloadD200, "txtReadFloadD200");
            this.txtReadFloadD200.Name = "txtReadFloadD200";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            resources.ApplyResources(this.button2, "button2");
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.label3.Name = "label3";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(237)))), ((int)(((byte)(218)))));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(87)))), ((int)(((byte)(36)))));
            this.label5.Name = "label5";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.txtTimeConnected);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.lblStatusConnectPLC);
            this.panel1.Controls.Add(this.txtGetPort);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.txtGetIpAddress);
            this.panel1.Controls.Add(this.buttonDisconnect);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btnConnect);
            this.panel1.Controls.Add(this.txtGetDevice);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.panel1.Name = "panel1";
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtTimeConnected
            // 
            resources.ApplyResources(this.txtTimeConnected, "txtTimeConnected");
            this.txtTimeConnected.ForeColor = System.Drawing.Color.Black;
            this.txtTimeConnected.Name = "txtTimeConnected";
            this.txtTimeConnected.Click += new System.EventHandler(this.txtTimeConnected_Click);
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label13.Name = "label13";
            // 
            // txtGetPort
            // 
            resources.ApplyResources(this.txtGetPort, "txtGetPort");
            this.txtGetPort.ForeColor = System.Drawing.Color.Black;
            this.txtGetPort.Name = "txtGetPort";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label11.Name = "label11";
            // 
            // txtGetIpAddress
            // 
            resources.ApplyResources(this.txtGetIpAddress, "txtGetIpAddress");
            this.txtGetIpAddress.ForeColor = System.Drawing.Color.Black;
            this.txtGetIpAddress.Name = "txtGetIpAddress";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label7.Name = "label7";
            // 
            // txtGetDevice
            // 
            resources.ApplyResources(this.txtGetDevice, "txtGetDevice");
            this.txtGetDevice.ForeColor = System.Drawing.Color.Black;
            this.txtGetDevice.Name = "txtGetDevice";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Name = "label2";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.txtTimeOut);
            this.panel2.Controls.Add(this.txtPort);
            this.panel2.Controls.Add(this.cbbListPLC);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.txtIPAddress);
            this.panel2.Controls.Add(this.label18);
            this.panel2.Controls.Add(this.label20);
            this.panel2.Controls.Add(this.label22);
            this.panel2.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panel2.Name = "panel2";
            // 
            // txtTimeOut
            // 
            resources.ApplyResources(this.txtTimeOut, "txtTimeOut");
            this.txtTimeOut.Name = "txtTimeOut";
            this.txtTimeOut.TextChanged += new System.EventHandler(this.txtTimeOut_TextChanged);
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label14.Name = "label14";
            // 
            // label16
            // 
            resources.ApplyResources(this.label16, "label16");
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label16.Name = "label16";
            // 
            // label18
            // 
            resources.ApplyResources(this.label18, "label18");
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label18.Name = "label18";
            // 
            // label20
            // 
            resources.ApplyResources(this.label20, "label20");
            this.label20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label20.Name = "label20";
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.label22.Name = "label22";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(232)))), ((int)(((byte)(255)))));
            this.panel3.Controls.Add(this.txtInformationConnect);
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.panel3.Name = "panel3";
            // 
            // txtInformationConnect
            // 
            resources.ApplyResources(this.txtInformationConnect, "txtInformationConnect");
            this.txtInformationConnect.Name = "txtInformationConnect";
            // 
            // panelQ01
            // 
            this.panelQ01.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.panelQ01, "panelQ01");
            this.panelQ01.Name = "panelQ01";
            this.panelQ01.Paint += new System.Windows.Forms.PaintEventHandler(this.panelQ01_Paint);
            // 
            // FormConnection
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panelQ01);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtReadFloadD200);
            this.Controls.Add(this.txtReadDworkD100);
            this.Controls.Add(this.txtReadD10);
            this.Controls.Add(this.txtFloatD200);
            this.Controls.Add(this.txtD100);
            this.Controls.Add(this.txtD0);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panelText);
            this.Name = "FormConnection";
            this.Load += new System.EventHandler(this.FormConnection_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonDisconnect;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label lblStatusConnectPLC;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.ComboBox cbbListPLC;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel panelText;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtD0;
        private System.Windows.Forms.TextBox txtD100;
        private System.Windows.Forms.TextBox txtFloatD200;
        private System.Windows.Forms.TextBox txtReadD10;
        private System.Windows.Forms.TextBox txtReadDworkD100;
        private System.Windows.Forms.TextBox txtReadFloadD200;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label txtGetDevice;
        private System.Windows.Forms.Label txtGetIpAddress;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label txtGetPort;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtTimeOut;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label txtInformationConnect;
        private System.Windows.Forms.Label txtTimeConnected;
        private System.Windows.Forms.Panel panelQ01;
    }
}