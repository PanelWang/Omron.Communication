using System;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace ComponentPanel.Omron.CMode
{
    public partial class MainForm : Form
    {
        /** C-Mode 采用 ASCII 编码格式
         * 报文格式：请求响应格式协议，
         * 
         * 起始符：@，固定帧头
         * 节点号：PLC的单元号，范围00~31，两个字符，默认是 00
         * 命令符：读取指令(RR\RL\RH\RC\RG\RD\RJ)、写入指令(WR\WL\WH\WC\WD\WJ)、其他指令(SC\MM\KS\KR)，两个字符
         * 操作符：命令符操作对应的参数，长度不固定
         * 校验码：采用的FCS校验，两个字符
         * 结束符：*CR，结束标记(*)+终止符(回车符CR，C#中用\r)
         * 
         * 发送指令：起始符+节点号+命令符+操作内容+校验码+结束符，校验码：起始符+节点号+命令符+操作内容 进行异或运算
         * 接收指令：起始符+节点号+命令符+状态码+操作内容+校验码+结束符，校验码：起始符+节点号+命令符+状态码+操作内容 进行异或运算
         * 
         * 状态码：
         * 00 正常完成
         * 01 PLC在运行状态下不能执行
         * 02 PLC在监控状态下不能执行
         * 04 地址超出区域
         * 13 FCS校验出错
         * 14 帧格式出错
         * 15 输入数据错误或数据超出规定范围
         * 
         * 发送读取案例：@00RD0000000553*\r，
         * RD：读取PLC的DM区数据
         * 00000005 = 0000(起始地址：十六进制地址，对应PLC的DM区的起始地址D0)+ 0005(读取数量：十六进制数量，连续读取5个字符，对应D0~D4)
         * 接收读取案例：@00RD000001000200030004000557*\r，
         * 0000010002000300040005 = 00(状态码)+0001(D0的值)+0002(D1的值)+0003(D2的值)+0004(D3的值)+0005(D4的值)
         * 
         * 发送写入案例：@00WD00000005000600070008000956*\r，
         * WD：写入PLC的DM区数据
         * 000000050006000700080009 = 0000(起始地址)+0005(D0写入的值)+0006(D1写入的值)+0007(D2写入的值)+0008(D3写入的值)+0009(D4写入的值)，写入D0~D4的值分别为5、6、7、8、9
         * 接收写入案例：@00WD0053*\r，
         * 00 状态码：正常完成
         * 
         * 发送控制PLC运行案例：@00SC0252*\r，
         * 接收控制PLC运行案例：@00SC0053*\r，00 状态码：正常完成
         * 发送控制PLC停止案例：@00SC0050*\r，
         * 接收控制PLC停止案例：@00SC0053*\r，00 状态码：正常完成
         * **/

        private SerialPort serialPort = null;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Cb_Port.Items.AddRange(SerialPort.GetPortNames());
            Cb_BaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            Cb_DataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            Cb_Parity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            Cb_StopBits.Items.AddRange(new object[] { "1", "1.5", "2" });
            Cb_Command.Items.AddRange(new object[] { "RR", "RD", "RH", "WR", "WD", "WH" });

            Cb_Port.SelectedIndex = 1;
            Cb_BaudRate.SelectedIndex = 0;
            Cb_DataBits.SelectedIndex = 2;
            Cb_Parity.SelectedIndex = 2;
            Cb_StopBits.SelectedIndex = 2;
            Cb_Command.SelectedIndex = 1;
        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            try
            {
                string portName = Cb_Port.SelectedItem.ToString();
                int baudRate = int.Parse(Cb_BaudRate.SelectedItem.ToString());
                Parity parity = (Parity)Enum.Parse(typeof(Parity), Cb_Parity.SelectedItem.ToString());
                int dataBits = int.Parse(Cb_DataBits.SelectedItem.ToString());
                StopBits stopBits = (StopBits)Enum.Parse(typeof(StopBits), Cb_StopBits.SelectedItem.ToString());

                serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                serialPort.DataReceived += SerialPort_DataReceived; ;
                serialPort.Open();

                EnableButton(true);
            }
            catch (Exception ex)
            {
                EnableButton(false);
                MessageBox.Show("串口打开失败: " + ex.Message);
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int count = serialPort.BytesToRead;
                if (count <= 0) return;

                byte[] buffer = new byte[count];
                int read = serialPort.Read(buffer, 0, count);
                if (read <= 0) return;
                string result = Encoding.ASCII.GetString(buffer, 0, read);
                AddMessage(result, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("接收数据失败: " + ex.Message);
                throw;
            }
        }


        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

        private void Btn_Read_Write_Click(object sender, EventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                string unit = Tb_Unit.Text.Trim();
                string start = Tb_StartAddr.Text.Trim();
                string data = Tb_SendData.Text.Trim();
                string command = Cb_Command.SelectedItem.ToString();

                string fcsData = $"@{unit}{command}{start}{data}";
                string fcsResult = FCSVerification(fcsData);
                string message = $"{fcsData}{fcsResult}*\r";

                serialPort.Write(message);
                AddMessage(message, false);
            }
            else
            {
                MessageBox.Show("请先连接串口！");
            }
        }

        private string FCSVerification(string data)
        {
            if (string.IsNullOrEmpty(data))
                throw new ArgumentException("data value cannot be null or empty.");

            byte temp = 0x00;
            byte[] buffer = Encoding.ASCII.GetBytes(data);
            foreach (var item in buffer)
            {
                temp ^= item;
            }
            return temp.ToString("X2");
        }

        private void EnableButton(bool isConnect)
        {
            Btn_Connect.Enabled = !isConnect;
            Btn_DisConnect.Enabled = isConnect;
        }

        private void AddMessage(string message, bool isRecevice)
        {
            if (!string.IsNullOrEmpty(message))
            {
                this.Invoke(new Action(() => {
                    Rtb_Message.AppendText($"{DateTime.Now.ToString("HH:mm:ss fff")} 【{(isRecevice ? "Rece" : "Send")}】：{message.Replace("\r", "\\r")}");
                    Rtb_Message.AppendText("\r\n");
                }));
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }
    }
}
