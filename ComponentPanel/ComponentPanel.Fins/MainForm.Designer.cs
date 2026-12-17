namespace ComponentPanel.Omron.Fins
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.Btn_DisConnect = new System.Windows.Forms.Button();
            this.Btn_Connect = new System.Windows.Forms.Button();
            this.Cb_StopBits = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Cb_DataBits = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Cb_Parity = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Cb_BaudRate = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Cb_Port = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Btn_Send = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Rtb_Message = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Tb_StartAddr = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Tb_Unit = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Tb_BitAddr = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Cb_Command = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Tb_Time = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.Cb_Area = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.Tb_Length = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.Tb_Data = new System.Windows.Forms.TextBox();
            this.Cb_Hex = new System.Windows.Forms.CheckBox();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.Btn_DisConnect);
            this.groupBox3.Controls.Add(this.Btn_Connect);
            this.groupBox3.Controls.Add(this.Cb_StopBits);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.Cb_DataBits);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.Cb_Parity);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.Cb_BaudRate);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.Cb_Port);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(12, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(492, 94);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "串口参数";
            // 
            // Btn_DisConnect
            // 
            this.Btn_DisConnect.Location = new System.Drawing.Point(358, 53);
            this.Btn_DisConnect.Name = "Btn_DisConnect";
            this.Btn_DisConnect.Size = new System.Drawing.Size(70, 23);
            this.Btn_DisConnect.TabIndex = 11;
            this.Btn_DisConnect.Text = "断开连接";
            this.Btn_DisConnect.UseVisualStyleBackColor = true;
            this.Btn_DisConnect.Click += new System.EventHandler(this.Btn_DisConnect_Click);
            // 
            // Btn_Connect
            // 
            this.Btn_Connect.Location = new System.Drawing.Point(285, 53);
            this.Btn_Connect.Name = "Btn_Connect";
            this.Btn_Connect.Size = new System.Drawing.Size(70, 23);
            this.Btn_Connect.TabIndex = 10;
            this.Btn_Connect.Text = "建立连接";
            this.Btn_Connect.UseVisualStyleBackColor = true;
            this.Btn_Connect.Click += new System.EventHandler(this.Btn_Connect_Click);
            // 
            // Cb_StopBits
            // 
            this.Cb_StopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_StopBits.FormattingEnabled = true;
            this.Cb_StopBits.Location = new System.Drawing.Point(201, 54);
            this.Cb_StopBits.Name = "Cb_StopBits";
            this.Cb_StopBits.Size = new System.Drawing.Size(80, 20);
            this.Cb_StopBits.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(147, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "停止位：";
            // 
            // Cb_DataBits
            // 
            this.Cb_DataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_DataBits.FormattingEnabled = true;
            this.Cb_DataBits.Location = new System.Drawing.Point(64, 54);
            this.Cb_DataBits.Name = "Cb_DataBits";
            this.Cb_DataBits.Size = new System.Drawing.Size(80, 20);
            this.Cb_DataBits.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "数据位：";
            // 
            // Cb_Parity
            // 
            this.Cb_Parity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Parity.FormattingEnabled = true;
            this.Cb_Parity.Location = new System.Drawing.Point(348, 25);
            this.Cb_Parity.Name = "Cb_Parity";
            this.Cb_Parity.Size = new System.Drawing.Size(80, 20);
            this.Cb_Parity.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(292, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "校验位：";
            // 
            // Cb_BaudRate
            // 
            this.Cb_BaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_BaudRate.FormattingEnabled = true;
            this.Cb_BaudRate.Location = new System.Drawing.Point(203, 25);
            this.Cb_BaudRate.Name = "Cb_BaudRate";
            this.Cb_BaudRate.Size = new System.Drawing.Size(80, 20);
            this.Cb_BaudRate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(148, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "波特率：";
            // 
            // Cb_Port
            // 
            this.Cb_Port.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Port.FormattingEnabled = true;
            this.Cb_Port.Location = new System.Drawing.Point(64, 25);
            this.Cb_Port.Name = "Cb_Port";
            this.Cb_Port.Size = new System.Drawing.Size(80, 20);
            this.Cb_Port.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "端口号：";
            // 
            // Btn_Send
            // 
            this.Btn_Send.Location = new System.Drawing.Point(394, 96);
            this.Btn_Send.Name = "Btn_Send";
            this.Btn_Send.Size = new System.Drawing.Size(63, 23);
            this.Btn_Send.TabIndex = 12;
            this.Btn_Send.Text = "发送消息";
            this.Btn_Send.UseVisualStyleBackColor = true;
            this.Btn_Send.Click += new System.EventHandler(this.Btn_Send_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.Rtb_Message);
            this.panel1.Location = new System.Drawing.Point(27, 140);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(444, 319);
            this.panel1.TabIndex = 13;
            // 
            // Rtb_Message
            // 
            this.Rtb_Message.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Rtb_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Rtb_Message.Location = new System.Drawing.Point(0, 0);
            this.Rtb_Message.Name = "Rtb_Message";
            this.Rtb_Message.Size = new System.Drawing.Size(442, 317);
            this.Rtb_Message.TabIndex = 0;
            this.Rtb_Message.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Cb_Hex);
            this.groupBox1.Controls.Add(this.Tb_Data);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.Btn_Send);
            this.groupBox1.Controls.Add(this.Tb_Length);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.Cb_Area);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.Tb_Time);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.Cb_Command);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.Tb_BitAddr);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.Tb_StartAddr);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.Tb_Unit);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(12, 112);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(492, 485);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            // 
            // Tb_StartAddr
            // 
            this.Tb_StartAddr.Location = new System.Drawing.Point(205, 29);
            this.Tb_StartAddr.Name = "Tb_StartAddr";
            this.Tb_StartAddr.Size = new System.Drawing.Size(58, 21);
            this.Tb_StartAddr.TabIndex = 7;
            this.Tb_StartAddr.Text = "0000";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(136, 33);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 12);
            this.label7.TabIndex = 6;
            this.label7.Text = "起始地址：";
            // 
            // Tb_Unit
            // 
            this.Tb_Unit.Location = new System.Drawing.Point(92, 29);
            this.Tb_Unit.Name = "Tb_Unit";
            this.Tb_Unit.Size = new System.Drawing.Size(41, 21);
            this.Tb_Unit.TabIndex = 5;
            this.Tb_Unit.Text = "00";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(36, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 4;
            this.label6.Text = "单元号：";
            // 
            // Tb_BitAddr
            // 
            this.Tb_BitAddr.Location = new System.Drawing.Point(322, 30);
            this.Tb_BitAddr.Name = "Tb_BitAddr";
            this.Tb_BitAddr.Size = new System.Drawing.Size(38, 21);
            this.Tb_BitAddr.TabIndex = 9;
            this.Tb_BitAddr.Text = "00";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(266, 34);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 8;
            this.label8.Text = "位地址：";
            // 
            // Cb_Command
            // 
            this.Cb_Command.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Command.FormattingEnabled = true;
            this.Cb_Command.Location = new System.Drawing.Point(93, 65);
            this.Cb_Command.Name = "Cb_Command";
            this.Cb_Command.Size = new System.Drawing.Size(62, 20);
            this.Cb_Command.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(49, 69);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 12);
            this.label9.TabIndex = 10;
            this.label9.Text = "指令：";
            // 
            // Tb_Time
            // 
            this.Tb_Time.Location = new System.Drawing.Point(250, 65);
            this.Tb_Time.Name = "Tb_Time";
            this.Tb_Time.Size = new System.Drawing.Size(29, 21);
            this.Tb_Time.TabIndex = 13;
            this.Tb_Time.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(161, 69);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 12);
            this.label10.TabIndex = 12;
            this.label10.Text = "响应等待时长：";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(282, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 12);
            this.label11.TabIndex = 14;
            this.label11.Text = "*10ms";
            // 
            // Cb_Area
            // 
            this.Cb_Area.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Area.FormattingEnabled = true;
            this.Cb_Area.Location = new System.Drawing.Point(379, 65);
            this.Cb_Area.Name = "Cb_Area";
            this.Cb_Area.Size = new System.Drawing.Size(78, 20);
            this.Cb_Area.TabIndex = 16;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(323, 69);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 12);
            this.label12.TabIndex = 15;
            this.label12.Text = "存储区：";
            // 
            // Tb_Length
            // 
            this.Tb_Length.Location = new System.Drawing.Point(93, 96);
            this.Tb_Length.Name = "Tb_Length";
            this.Tb_Length.Size = new System.Drawing.Size(40, 21);
            this.Tb_Length.TabIndex = 18;
            this.Tb_Length.Text = "0004";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(25, 100);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(65, 12);
            this.label13.TabIndex = 17;
            this.label13.Text = "数据长度：";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(136, 101);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(65, 12);
            this.label14.TabIndex = 19;
            this.label14.Text = "写入数据：";
            // 
            // Tb_Data
            // 
            this.Tb_Data.Location = new System.Drawing.Point(205, 96);
            this.Tb_Data.Name = "Tb_Data";
            this.Tb_Data.Size = new System.Drawing.Size(186, 21);
            this.Tb_Data.TabIndex = 20;
            // 
            // Cb_Hex
            // 
            this.Cb_Hex.AutoSize = true;
            this.Cb_Hex.Location = new System.Drawing.Point(379, 33);
            this.Cb_Hex.Name = "Cb_Hex";
            this.Cb_Hex.Size = new System.Drawing.Size(42, 16);
            this.Cb_Hex.TabIndex = 21;
            this.Cb_Hex.Text = "HEX";
            this.Cb_Hex.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 609);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "欧姆龙Hostlink协议Fins模式通信";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button Btn_DisConnect;
        private System.Windows.Forms.Button Btn_Connect;
        private System.Windows.Forms.ComboBox Cb_StopBits;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox Cb_DataBits;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox Cb_Parity;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox Cb_BaudRate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox Cb_Port;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Btn_Send;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox Rtb_Message;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox Tb_BitAddr;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox Tb_StartAddr;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Tb_Unit;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox Cb_Command;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox Tb_Time;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox Cb_Area;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox Tb_Length;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox Tb_Data;
        private System.Windows.Forms.CheckBox Cb_Hex;
    }
}

