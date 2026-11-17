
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTimeOut = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.cbbListPLC = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.label22 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTimeConnected = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtGetPort = new System.Windows.Forms.Label();
            this.txtGetIpAddress = new System.Windows.Forms.Label();
            this.txtGetDevice = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblStatusConnectPLC = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtInformationConnect = new System.Windows.Forms.Label();
            this.panelQ01 = new System.Windows.Forms.Panel();
            this.txtReadFloadD200 = new System.Windows.Forms.TextBox();
            this.txtReadDworkD100 = new System.Windows.Forms.TextBox();
            this.txtReadD10 = new System.Windows.Forms.TextBox();
            this.txtFloatD200 = new System.Windows.Forms.TextBox();
            this.txtD100 = new System.Windows.Forms.TextBox();
            this.txtD0 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panelText = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panelQ01);
            this.panel1.Controls.Add(this.txtReadFloadD200);
            this.panel1.Controls.Add(this.txtReadDworkD100);
            this.panel1.Controls.Add(this.txtReadD10);
            this.panel1.Controls.Add(this.txtFloatD200);
            this.panel1.Controls.Add(this.txtD100);
            this.panel1.Controls.Add(this.txtD0);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panelText);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel6, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.tableLayoutPanel6);
            this.panel2.Controls.Add(this.tableLayoutPanel5);
            this.panel2.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.panel2.Name = "panel2";
            // 
            // tableLayoutPanel6
            // 
            resources.ApplyResources(this.tableLayoutPanel6, "tableLayoutPanel6");
            this.tableLayoutPanel6.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.txtTimeOut, 1, 3);
            this.tableLayoutPanel6.Controls.Add(this.label6, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.txtPort, 1, 2);
            this.tableLayoutPanel6.Controls.Add(this.label12, 0, 3);
            this.tableLayoutPanel6.Controls.Add(this.txtIPAddress, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.cbbListPLC, 1, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Name = "label1";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label4.Name = "label4";
            // 
            // txtTimeOut
            // 
            resources.ApplyResources(this.txtTimeOut, "txtTimeOut");
            this.txtTimeOut.Name = "txtTimeOut";
            this.txtTimeOut.TextChanged += new System.EventHandler(this.txtTimeOut_TextChanged_1);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label6.Name = "label6";
            // 
            // txtPort
            // 
            resources.ApplyResources(this.txtPort, "txtPort");
            this.txtPort.Name = "txtPort";
            this.txtPort.TextChanged += new System.EventHandler(this.txtPort_TextChanged_1);
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label12.Name = "label12";
            // 
            // txtIPAddress
            // 
            resources.ApplyResources(this.txtIPAddress, "txtIPAddress");
            this.txtIPAddress.Name = "txtIPAddress";
            // 
            // cbbListPLC
            // 
            this.cbbListPLC.AllowDrop = true;
            resources.ApplyResources(this.cbbListPLC, "cbbListPLC");
            this.cbbListPLC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbListPLC.FormattingEnabled = true;
            this.cbbListPLC.Items.AddRange(new object[] {
            resources.GetString("cbbListPLC.Items"),
            resources.GetString("cbbListPLC.Items1")});
            this.cbbListPLC.Name = "cbbListPLC";
            this.cbbListPLC.SelectedIndexChanged += new System.EventHandler(this.cbbListPLC_SelectedIndexChanged);
            // 
            // tableLayoutPanel5
            // 
            resources.ApplyResources(this.tableLayoutPanel5, "tableLayoutPanel5");
            this.tableLayoutPanel5.Controls.Add(this.label22, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnSave, 1, 0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            // 
            // label22
            // 
            resources.ApplyResources(this.label22, "label22");
            this.label22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.label22.Name = "label22";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.button2_Click);
            // 
            // panel6
            // 
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.Controls.Add(this.tableLayoutPanel4);
            this.panel6.Controls.Add(this.tableLayoutPanel3);
            this.panel6.Controls.Add(this.tableLayoutPanel2);
            this.panel6.Cursor = System.Windows.Forms.Cursors.Default;
            this.panel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.panel6.Name = "panel6";
            // 
            // tableLayoutPanel4
            // 
            resources.ApplyResources(this.tableLayoutPanel4, "tableLayoutPanel4");
            this.tableLayoutPanel4.Controls.Add(this.buttonDisconnect, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnConnect, 1, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            // 
            // buttonDisconnect
            // 
            this.buttonDisconnect.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.buttonDisconnect, "buttonDisconnect");
            this.buttonDisconnect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            this.buttonDisconnect.Name = "buttonDisconnect";
            this.buttonDisconnect.UseVisualStyleBackColor = false;
            this.buttonDisconnect.Click += new System.EventHandler(this.buttonDisconnect_Click_2);
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(94)))), ((int)(((byte)(215)))));
            resources.ApplyResources(this.btnConnect, "btnConnect");
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click_1);
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.txtTimeConnected, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.label11, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtGetPort, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtGetIpAddress, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.txtGetDevice, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label13, 0, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Name = "label2";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label7.Name = "label7";
            // 
            // txtTimeConnected
            // 
            resources.ApplyResources(this.txtTimeConnected, "txtTimeConnected");
            this.txtTimeConnected.ForeColor = System.Drawing.Color.Black;
            this.txtTimeConnected.Name = "txtTimeConnected";
            this.txtTimeConnected.Click += new System.EventHandler(this.txtTimeConnected_Click_1);
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label11.Name = "label11";
            // 
            // txtGetPort
            // 
            resources.ApplyResources(this.txtGetPort, "txtGetPort");
            this.txtGetPort.ForeColor = System.Drawing.Color.Black;
            this.txtGetPort.Name = "txtGetPort";
            // 
            // txtGetIpAddress
            // 
            resources.ApplyResources(this.txtGetIpAddress, "txtGetIpAddress");
            this.txtGetIpAddress.ForeColor = System.Drawing.Color.Black;
            this.txtGetIpAddress.Name = "txtGetIpAddress";
            // 
            // txtGetDevice
            // 
            resources.ApplyResources(this.txtGetDevice, "txtGetDevice");
            this.txtGetDevice.ForeColor = System.Drawing.Color.Black;
            this.txtGetDevice.Name = "txtGetDevice";
            this.txtGetDevice.Click += new System.EventHandler(this.txtGetDevice_Click);
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label13.Name = "label13";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel4, 1, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(68)))));
            this.label3.Name = "label3";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblStatusConnectPLC);
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Name = "panel4";
            // 
            // lblStatusConnectPLC
            // 
            resources.ApplyResources(this.lblStatusConnectPLC, "lblStatusConnectPLC");
            this.lblStatusConnectPLC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(215)))), ((int)(((byte)(218)))));
            this.lblStatusConnectPLC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.lblStatusConnectPLC.Name = "lblStatusConnectPLC";
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.panel3);
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Name = "panel5";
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
            // 
            // txtReadFloadD200
            // 
            resources.ApplyResources(this.txtReadFloadD200, "txtReadFloadD200");
            this.txtReadFloadD200.Name = "txtReadFloadD200";
            this.txtReadFloadD200.TextChanged += new System.EventHandler(this.txtReadFloadD200_TextChanged);
            // 
            // txtReadDworkD100
            // 
            resources.ApplyResources(this.txtReadDworkD100, "txtReadDworkD100");
            this.txtReadDworkD100.Name = "txtReadDworkD100";
            this.txtReadDworkD100.TextChanged += new System.EventHandler(this.txtReadDworkD100_TextChanged);
            // 
            // txtReadD10
            // 
            resources.ApplyResources(this.txtReadD10, "txtReadD10");
            this.txtReadD10.Name = "txtReadD10";
            this.txtReadD10.TextChanged += new System.EventHandler(this.txtReadD10_TextChanged_1);
            // 
            // txtFloatD200
            // 
            resources.ApplyResources(this.txtFloatD200, "txtFloatD200");
            this.txtFloatD200.Name = "txtFloatD200";
            this.txtFloatD200.TextChanged += new System.EventHandler(this.txtFloatD200_TextChanged_1);
            // 
            // txtD100
            // 
            resources.ApplyResources(this.txtD100, "txtD100");
            this.txtD100.Name = "txtD100";
            this.txtD100.TextChanged += new System.EventHandler(this.txtD100_TextChanged_1);
            // 
            // txtD0
            // 
            resources.ApplyResources(this.txtD0, "txtD0");
            this.txtD0.Name = "txtD0";
            this.txtD0.TextChanged += new System.EventHandler(this.txtD0_TextChanged_1);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // panelText
            // 
            this.panelText.BackColor = System.Drawing.Color.Red;
            resources.ApplyResources(this.panelText, "panelText");
            this.panelText.Name = "panelText";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // FormConnection
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panel1);
            this.Name = "FormConnection";
            this.Load += new System.EventHandler(this.FormConnection_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label txtInformationConnect;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label txtTimeConnected;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblStatusConnectPLC;
        private System.Windows.Forms.Label txtGetPort;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label txtGetIpAddress;
        private System.Windows.Forms.Button buttonDisconnect;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label txtGetDevice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtTimeOut;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.ComboBox cbbListPLC;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Panel panelQ01;
        private System.Windows.Forms.TextBox txtReadFloadD200;
        private System.Windows.Forms.TextBox txtReadDworkD100;
        private System.Windows.Forms.TextBox txtReadD10;
        private System.Windows.Forms.TextBox txtFloatD200;
        private System.Windows.Forms.TextBox txtD100;
        private System.Windows.Forms.TextBox txtD0;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panelText;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Timer timer1;
    }
}