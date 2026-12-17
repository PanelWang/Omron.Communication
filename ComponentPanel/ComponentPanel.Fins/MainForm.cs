using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentPanel.Omron.Fins
{
    public partial class MainForm : Form
    {
        /** Fins 采用 二进制编码格式
        * 报文格式：请求响应格式协议，
        * 
        * 发送报文：起始符+指令帧+校验码+结束符
        * 接收报文：起始符+响应帧+校验码+结束符
        * 
        * 读取数据：Header+Unit No+Header Code+Response Wait+ICF+DA2+SA2+SID+MRC+SRC+Area+Address+Length+FCS+Terminator
        * 响应数据：Header+Unit No+Header Code+Reserve+ICF+DA2+SA2+SID+MRC+SRC+End Code+Value+FCS+Terminator
        * @00FA000000000010182000000000578*\r
        * @00FA0040000000010100000001000200030004000542*\r
        *
        * 写入数据：Header+Unit No+Header Code+Response Wait+ICF+DA2+SA2+SID+MRC+SRC+Area+Address+Length+Value+FCS+Terminator  相比读取数据多了Value
        * 响应数据：Header+Unit No+Header Code+Reserve+ICF+DA2+SA2+SID+MRC+SRC+End Code+FCS+Terminator  相比读取数据少了Value
        * 
        * Header：固定值@  一个字节数
        * Unit No: PLC的单元号，范围00~31，默认00    两个字节数
        * Header Code：固定值FA   两个字节数
        * Response Wait：单位 10ms   0 表示无延迟立即响应，2 表示延迟20ms  一个字节数
        * Reserve：固定值00    两个字节数
        * ICF: 00 命令，40 响应    两个字节数
        * DA2: 目标单元号，固定值00  两个字节数
        * SA2：源单元号，固定值00  两个字节数
        * SID：固定值00    两个字节数
        * MRC：主请求码 01 管内存区（DM/CIO/WR/HR 区）  两个字节数
        * SRC：次请求码 01 读取  02 写入  两个字节数
        * Area：存储区对应的值(82:DM区字访问、30:CIO区位访问、B0:CIO区字访问、B3:AR辅助区字访问等等)  两个字节数
        * Address：起始地址+位地址    六个字节数
        * Length：读取长度    四个字节数
        * End Code：结束符    四个字节数
        * Value：数值   Length*2个字节数
        * FCS：校验码   两个字节数
        * Terminator：固定值*CR  0x2A 0x0D  两个字节数
        * 
        * End Code：结束符
        * 0000	正常完成
        * 0101	目标节点号不对/节点不存在
        * 0102	目标单元号不对
        * 0105	响应超时
        * 0201	命令码不支持（MRC/SRC 写错或机型不支持）
        * 0301	目标地址异常（地址越界/区代码错）
        * 1001	命令长度超过上限
        * 
        * **/

        private SerialPort serialPort = null;
        private bool isHex = false;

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
            Cb_Command.Items.AddRange(new object[] { "读取", "写入" });
            Cb_Area.Items.AddRange(new object[] { "82:DM区", "B0:CIO区", "B3:AR辅助区" });

            Cb_Port.SelectedIndex = 1;
            Cb_BaudRate.SelectedIndex = 0;
            Cb_DataBits.SelectedIndex = 2;
            Cb_Parity.SelectedIndex = 2;
            Cb_StopBits.SelectedIndex = 2;
            Cb_Command.SelectedIndex = 0;
            Cb_Area.SelectedIndex = 0;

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
                serialPort.DataReceived += SerialPort_DataReceived;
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

                if (isHex)
                {
                    string hex = BitConverter.ToString(Encoding.ASCII.GetBytes(result));
                    result = hex.Replace("-", " ");
                }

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

        private void Btn_Send_Click(object sender, EventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                string unit = Tb_Unit.Text.Trim();
                string start = Tb_StartAddr.Text.Trim();
                string bit = Tb_BitAddr.Text.Trim();
                isHex = Cb_Hex.Checked;
                string code = Cb_Command.SelectedIndex == 0 ? "0101" : "0102";
                string time = Tb_Time.Text.Trim();
                string data = Tb_Data.Text.Trim();
                string area = Cb_Area.SelectedIndex == 0 ? "82" : (Cb_Area.SelectedIndex == 1 ? "B0" : "B3");
                string length = Tb_Length.Text.Trim();

                data = Cb_Command.SelectedIndex == 0 ? "" : data;

                string fcsData = $"@{unit}FA{time}00000000{code}{area}{start}{bit}{length}{data}";
                string fcsResult = FCSVerification(fcsData);
                string message = $"{fcsData}{fcsResult}*\r";

                serialPort.Write(message);

                if (isHex)
                {
                    string hex = BitConverter.ToString(Encoding.ASCII.GetBytes(message));
                    message = hex.Replace("-", " ");
                }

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
