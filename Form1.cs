using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Tsc_OS_Test.Struct;
using Tsc_OS_Test.Enity;
using Tsc_OS_Test.AllSql;
using System.Configuration;
using HslCommunication;
using HslCommunication.Profinet.Omron;
using Tsc_OS_Test.equipment;
using HslCommunication.Core.Device;
using KeyboardHookApp;
using System.IO;

namespace Tsc_OS_Test
{
    public partial class Form1 : Form
    {
     
        private FormResizeHelper resizeHelper;
        Ostest rostest = new Ostest();
        string WorkOrder;
        string SMQ = "";
        string machineNo;
        string machineLineNo;
        int OKNG;//显示的结果
        String OKNGout;
        OmronFinsNet omrontcp;
        public static IPlcCommunicator plc;
        string code_Length;
        private Timer mytimer;
        bool signal = true;//没做完不能清空
        private System.Threading.SemaphoreSlim semaphore = new System.Threading.SemaphoreSlim(1, 1); // ✅ 控制并发
        private DateTime lastScanTime = DateTime.MinValue;       // ✅ 扫码时间戳
        private const int scanIntervalMs = 400;                    // ✅ 最小扫码间隔
        private System.Windows.Forms.Timer checkTimer;
        private bool isScanning = false;
        private string lastScannedCode = "";
        private DateTime lastHandledTime = DateTime.MinValue;
        string GB = ConfigurationManager.AppSettings["GB"];
        string NA = ConfigurationManager.AppSettings["NA"];
        string EU = ConfigurationManager.AppSettings["EU"];
        string[] FD=new string[3];

        public Form1()

        {   
            InitializeComponent();
            if (!HslCommunication.Authorization.SetAuthorizationCode("b23b00e2-ce46-4bfc-b33c-71c47c2c11c2"))
            {
                System.Windows.Forms.MessageBox.Show("HslCommunication 授权码无效，请联系开发者获取授权码。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //this.MinimumSize = new Size(800, 600);  // 限制最小宽高
            //假设窗体的初始宽度和高度
            resizeHelper = new FormResizeHelper(this.Width, this.Height);

            // 写入所有控件信息到 Tag
            resizeHelper.WriteInTags(this);
            this.SNInformation_textBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SNInformation_textBox_KeyDown);
            // 初始化 Omron PLC 连接，设定 IP 地址和端口
            try
            {
                AppSettingsReader reader = new AppSettingsReader();
                string PLC = reader.GetValue("ip_plc", typeof(string)).ToString();
                int _port = (int)reader.GetValue("port_plc", typeof(int));
                var client = new OmronFinsNet(PLC, _port);
                plc = new HslPlcCommunicator(client);
                //mytimer = new Timer();
                //mytimer.Interval = 1000;
                //mytimer.Tick += Mytime_Tick;
                //mytimer.Enabled = true;
                Timer myTimer = new Timer();
                myTimer.Interval = 1000;  // 设置 1 秒触发一次
                myTimer.Tick += Mytime_Tick2;
                myTimer.Start();
              
            }
            catch (Exception ex) {
                LogInfo1(ex.Message,false);
            }
        }

        #region//resize
        private void Form1_Resize(object sender, EventArgs e)
        {
            resizeHelper.HandleResize(this);
        }
        #endregion
        #region//确认
        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Sure_button_Click(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(WorkNumber_textBox.Text, @"^[a-zA-Z0-9]{8}$"))
            {
                LogInfo1("工号输入有误，必须是8位数字，请重新输入",false);
                this.WorkNumber_textBox.Focus();
            }
            else
            {
                WorkNumber_textBox.Enabled = false;
                Sure_button.Visible = false;
                Class_comboBox.Enabled = false;
                combox_Materialnumber.Enabled = false;
                this.SNInformation_textBox.Focus();
                LogInfo1("等待扫码",true);
            }
            //this.SNInformation_textBox.Focus();
        }
        #endregion
        #region //日志信息
        private Dictionary<int, Color> messageColors = new Dictionary<int, Color>();
        private void InitializeListBox()
        {
            // 设置ListBox为自定义绘制模式
            listBox1.DrawMode = DrawMode.OwnerDrawVariable; // 使用可变高度模式
            listBox1.DrawItem += ListBox1_DrawItem;
            listBox1.MeasureItem += ListBox1_MeasureItem; // 添加测量项事件
        }

        private void ListBox1_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index >= 0 && e.Index < listBox1.Items.Count)
            {
                string itemText = listBox1.Items[e.Index].ToString();

                // 计算文本所需高度（考虑自动换行）
                using (Graphics g = listBox1.CreateGraphics())
                {
                    SizeF textSize = g.MeasureString(
                        itemText,
                        listBox1.Font,
                        listBox1.ClientSize.Width - 10, // 留出边距
                        StringFormat.GenericDefault
                    );

                    // 设置项高度，至少为默认高度
                    e.ItemHeight = Math.Max(20, (int)Math.Ceiling(textSize.Height) + 4);
                    e.ItemWidth = listBox1.ClientSize.Width;
                }
            }
        }

        private void ListBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            // 确保索引有效
            if (e.Index >= 0 && e.Index < listBox1.Items.Count)
            {
                // 获取项的文本
                string itemText = listBox1.Items[e.Index].ToString();

                // 绘制背景
                e.DrawBackground();

                // 确定文本颜色
                Color textColor = messageColors.ContainsKey(e.Index)
                    ? messageColors[e.Index]
                    : listBox1.ForeColor;

                // 设置文本格式（自动换行）
                StringFormat format = new StringFormat
                {
                    Trimming = StringTrimming.None,
                    FormatFlags = StringFormatFlags.LineLimit,
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center
                };

                // 留出边距
                Rectangle textRect = new Rectangle(
                    e.Bounds.X + 2,
                    e.Bounds.Y + 2,
                    e.Bounds.Width - 4,
                    e.Bounds.Height - 4
                );

                // 绘制文本
                using (Brush brush = new SolidBrush(textColor))
                {
                    e.Graphics.DrawString(itemText, e.Font, brush, textRect, format);
                }

                // 绘制焦点矩形
                e.DrawFocusRectangle();
            }
        }

        private void LogInfo1(string msg, bool isError)
        {
            var time = DateTime.Now;
            var message = time.ToString("HH:mm:ss") + " : " + msg;
            var color = isError ? Color.Black : Color.Red;

            Task.Run(() =>
            {
                Action updateAction = () =>
                {
                    // 记录当前项数，用于之后的颜色映射
                    int startIndex = listBox1.Items.Count;

                    // 清除旧消息
                    if (startIndex > 18)
                    {
                        listBox1.Items.Clear();
                        messageColors.Clear();
                        startIndex = 0;
                    }

                    // 添加新消息
                    listBox1.Items.Add(message);

                    // 记录新消息的颜色
                    messageColors[startIndex] = color;

                    // 滚动到最新消息
                    listBox1.TopIndex = listBox1.Items.Count - 1;
                    listBox1.SelectedIndex = listBox1.Items.Count - 1;
                };

                if (listBox1.InvokeRequired)
                {
                    Invoke(updateAction);
                }
                else
                {
                    updateAction.Invoke();
                }
            });
        }

        //private void LogInfo(string msg)
        //{
        //    var time = DateTime.Now;
        //    Task.Run(new Action(() =>
        //    {
        //        if (listBox1.Items.Count > 18)
        //        {
        //            if (!listBox1.InvokeRequired)
        //            {
        //                listBox1.Items.Clear();
        //                listBox1.Items.Add(time.ToString("HH:mm:ss") + " : " + msg);
        //                listBox1.TopIndex = listBox1.Items.Count - (int)(listBox1.Height / listBox1.ItemHeight);
        //                listBox1.SetSelected(listBox1.Items.Count - 1, true);
                      

        //            }
        //            else
        //            {
        //                Invoke(new Action(() =>
        //                {
        //                    listBox1.Items.Clear();
        //                    listBox1.Items.Add(time.ToString("HH:mm:ss") + " : " + msg);
        //                    listBox1.TopIndex = listBox1.Items.Count - (int)(listBox1.Height / listBox1.ItemHeight);
        //                    listBox1.SetSelected(listBox1.Items.Count - 1, true);
                           

        //                }));
        //            }
        //        }
        //        else
        //        {
        //            if (!listBox1.InvokeRequired)
        //            {
        //                listBox1.Items.Add(time.ToString("HH:mm:ss") + " : " + msg);
        //                listBox1.TopIndex = listBox1.Items.Count - (int)(listBox1.Height / listBox1.ItemHeight);
        //                listBox1.SetSelected(listBox1.Items.Count - 1, true);
                    
        //            }
        //            else
        //            {
        //                Invoke(new Action(() =>
        //                {

        //                    listBox1.Items.Add(time.ToString("HH:mm:ss") + " : " + msg);
        //                    listBox1.TopIndex = listBox1.Items.Count - (int)(listBox1.Height / listBox1.ItemHeight);
        //                    listBox1.SetSelected(listBox1.Items.Count - 1, true);
                           

        //                }));
        //            }
        //        }

        //    }));

        //}
       
        #endregion
        #region//FORMLOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            Class_comboBox.SelectedIndex = 0;
            AppSettingsReader reader = new AppSettingsReader();
            machineNo = ConfigurationManager.AppSettings["MachineNO"];
            machineLineNo = ConfigurationManager.AppSettings["MachineLineNO"];
            code_Length = ConfigurationManager.AppSettings["Qcode_Length"];

            LineTSC_result_label.Text = machineLineNo;
            MachineName_result_label.Text = machineNo;
            String Foolproof1 = "GB";
            String Foolproof2 = "NA";
            String Foolproof3 = "EU";
            FD[0] = Foolproof1;
            FD[1] = Foolproof2;
            FD[2] = Foolproof3;
            combox_Materialnumber.DataSource = FD;
            combox_Materialnumber.SelectedIndex = 0;

            this.WindowState = FormWindowState.Maximized; // 设为最大化
            float fontSize = Math.Max(Math.Min(SNInformation_textBox.Width / 10, 30), 12); // 字体大小基于宽度计算，最小 12，最大 24
            SNInformation_textBox.Font = new Font("Arial", fontSize); // 设置字体大小
            InitializeListBox();
            checkTimer = new System.Windows.Forms.Timer();
            checkTimer.Interval = 100; // 每500ms检查一次
            checkTimer.Tick += CheckD22;
            checkTimer.Start();
        }
        #endregion
        #region//清空
        /// <summary>
        /// 清空
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Clear_button_Click(object sender, EventArgs e)
        {
            if (signal)
            {
                //signal = false;
                WorkNumber_textBox.Enabled = true;
                Sure_button.Visible = true;
                Class_comboBox.Enabled = true;
                combox_Materialnumber.Enabled = true;
                this.WorkNumber_textBox.Clear();
                this.WorkNumber_textBox.Focus();
                this.SNInformation_textBox.Clear();
                SNInformation_textBox.ReadOnly = false;
            }
            else
            {
                LogInfo1("产品正在测试请勿清",false);
            }
            //SNInformation_textBox.ReadOnly = false;
        }
        #endregion
        #region//扫码
        private async void SNInformation_textBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (isScanning) return; // ✅ 正在处理，忽略重复触发
                isScanning = true;
                // ✅ 防止扫码枪快速重复触发
                var now = DateTime.Now;
                if ((now - lastScanTime).TotalMilliseconds < scanIntervalMs)
                {
                    isScanning = false; // ✅ 恢复状态
                    return;
                }
                lastScanTime = now;

                // ✅ 防止并发执行
                // ✅ 防止并发执行
                if (!await semaphore.WaitAsync(0))
                {
                    isScanning = false; // ✅ 恢复状态
                    return;
                }
                try
                {
                    SMQ = SNInformation_textBox.Text;

                    //if (SMQ == lastScannedCode)
                    //{
                    //    LogInfo1("重复扫码，忽略：" + SMQ, false);
                    //    return;
                    //}
                    //lastScannedCode = SMQ;
                    if (SMQ == lastScannedCode && (DateTime.Now - lastHandledTime).TotalMilliseconds < 1000)
                    {
                        LogInfo1("重复扫码，忽略：" + SMQ, false);
                        return;
                    }
                    lastScannedCode = SMQ;
                    lastHandledTime = DateTime.Now;
                    this.Invoke(new MethodInvoker(delegate () 
                    {
                        RESULT_label.Text = "";
                        RESULT_label.BackColor = Color.LightGray;  // 绿色背景更醒目
                      

                    }));
                    this.SNInformation_textBox.KeyDown -= new System.Windows.Forms.KeyEventHandler(this.SNInformation_textBox_KeyDown);
                    //GlobalKeyboardHook.SetHook();
                    if (Sure_button.Visible)
                    {

                        LogInfo1("请先录入员工信息",false);
                        return;
                       
                       
                    }
                    SMQ = SNInformation_textBox.Text;
                    
                    if (SMQ.Length.ToString()!= code_Length)
                    {
                        //LogInfo1("SN输入有误，必须是8位数字或字母且不能为空，请重新输入");
                        LogInfo1("SN输入有误--" + SMQ + "\n必须是"+code_Length+"位数字或字母且不能为空，请重新输入",false);
                        return;
                       
                    }
                    string fd = string.Empty;
                    this.Invoke(new Action(() =>
                    {
                     
                        fd = combox_Materialnumber.Text;//左边的防呆的combox
                    }));
                    string selectedRegion = fd.ToUpper();
                    bool isRegionMatch = false;

                    if (selectedRegion == "NA" && SMQ.Contains(NA))
                        isRegionMatch = true;
                    else if (selectedRegion == "EU" && SMQ.Contains(EU))
                        isRegionMatch = true;
                    else if (selectedRegion == "GB" && SMQ.Contains(GB))
                        isRegionMatch = true;
                    if (!isRegionMatch)
                    {
                        LogInfo1("区域码选择错误重新选择", false);
                        return;
                    }

                    SNInformation_textBox.ReadOnly = true;
                    aoi aoiVo = new aoi();//上一站表
                    Ostest ostest = new Ostest();//这一站
                    Foolproof_Samples sample = new Foolproof_Samples();//防呆的

                    aoiVo.JobNo = SNInformation_textBox.Text;
                    sample.JobNo = SNInformation_textBox.Text;
                    ostest.JobNo = SNInformation_textBox.Text;
                    LogInfo1("录入的产品码为：" + SNInformation_textBox.Text,true);
                    FoolproofSampleSql sampleSql = new FoolproofSampleSql();

                    string Anti_fool_card_station = sampleSql.QuerySampleResult(sample);//防呆正常做还是做测试

                    if (Anti_fool_card_station.Equals("OK"))//不卡站
                    {
                        //直接做
                        //LogInfo1("通知PLC读值");
                        SMQ = SNInformation_textBox.Text;
                        WorkOrder = "123456";
                        await OnlinePlc();
                    }
                    else//卡站
                    {
                        aoiSql asql = new aoiSql();
                        string WorkOrder1 = asql.QueryAoiResult(aoiVo);
                        OstestSql OsSql = new OstestSql();
                        string WorkOrder2 = OsSql.QueryRMGResult(ostest);

                        if (WorkOrder1.Equals("ng"))//上一站
                        {
                            

                            LogInfo1(SNInformation_textBox.Text + " 上一站不合格或不存在",false);

                            SMQ = SNInformation_textBox.Text;
                          
                            return;
                        }
                        else if (!WorkOrder2.Equals("ok"))//本站
                        {
                            LogInfo1(WorkOrder2,false);
                            SMQ = SNInformation_textBox.Text;
                           
                            return;
                        }
                        else
                        {
                            //LogInfo1("通知PLC读值");
                            WorkOrder = WorkOrder1;//上一站的工单
                            await OnlinePlc();


                        }
                    }

                    SMQ = SNInformation_textBox.Text;
                  
                }
                catch (Exception ex)
                {
                    LogInfo1(ex.Message,false);
                 
                }
                finally
                {
                    StartTask();
                    signal = true;
                    semaphore.Release(); // ✅ 确保无论 UI 是否成功恢复，都释放信号量
                    isScanning = false; // ✅ 恢复状态
                    ////lastScannedCode = ""; // ✅ 清除，允许再次扫码同一个码
                }
            }

        }
        private async void StartTask()
        {
            await Task.Run(() =>
            {
                this.SNInformation_textBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SNInformation_textBox_KeyDown);
                //GlobalKeyboardHook.SetHook(); // 重新启用钩子
                Invoke(new Action(() =>
                {
                    SNInformation_textBox.ReadOnly = false;
                    SNInformation_textBox.Text = SMQ;
                    SNInformation_textBox.Clear();
                    SNInformation_textBox.Focus();
                    //SNInformation_textBox.SelectAll();

                }));
            });


        }
        #endregion
        #region//流程
        private async Task OnlinePlc()//通信流程
        {
            try
            {
                await NoticAsync();
                Ostest testOs = new Ostest();
                OKNG = plc.ReadShort16("D200");//读取的结果
                this.Invoke(new MethodInvoker(delegate
                {
                    if (OKNG == 1)
                    {

                        RESULT_label.Text = "PASS";
                        RESULT_label.ForeColor = Color.White;  // 让字体变成白色
                        RESULT_label.BackColor = Color.Green;  // 绿色背景更醒目

                    }
                    else
                    {


                        RESULT_label.Text = "FAIL";
                        RESULT_label.ForeColor = Color.White;   // 让字体变成白色
                        RESULT_label.BackColor = Color.Red;     // 红色背景，醒目
                    }
                    plc.Write("D200", 0);
                    //testOs.JobID = 1;
                    testOs.WorkShift = Class_comboBox.Text;
                    testOs.JobNo = SNInformation_textBox.Text;
                    testOs.CreateUser = WorkNumber_textBox.Text;
                    testOs.Result = RESULT_label.Text; ;
                    testOs.WorkOrder = WorkOrder;
                    testOs.Equipment = machineNo;
                    testOs.Line = machineLineNo;
                    //testOs.CreateDate = DateTime.Now;
                    testOs.DelFlag = "0";
                }));
                //插入数据库

                OstestSql valuesql = new OstestSql();
                valuesql.insertvalue(testOs);
                LogInfo1("产品:" + testOs.JobNo + "最终结果为"+testOs.Result+"上传成功！",true);
                await Statisticaltime();
            }
            catch (Exception ex)
            {
                LogInfo1(ex.Message,false);
            }
            finally
            {
                plc.Write("D206", 1);

            }
        }

        //public void Notic()
        //{
        //    signal = false;
        //    plc.Write("D202", 1);
        //    LogInfo1("机台可以启动，等待plc返回信号,请稍等。。。。。",true);

        //    getcontinue();
        //}
        //public void getcontinue()
        //{
        //    System.Threading.Thread.Sleep(1500);
        //    if (plc.ReadInt32("D204") == 1)//plc告诉上位机数据已经存入内存
        //    {
        //        plc.Write("D204", 0);
        //        LogInfo1("数据读取中。。。。。",true);
        //    }
        //    else
        //    {
        //        getcontinue();
        //    }
        //}
        public async Task NoticAsync()
        {
            signal = false;
            plc.Write("D202", 1);
            LogInfo1("机台可以启动，等待plc返回信号,请稍等。。。。。", true);
            await getcontinueAsync(); // ✅ 异步等待
        }
        public async Task getcontinueAsync()
        {
            while (true)
            {
                await Task.Delay(1500); // ✅ 非阻塞等待
                if (plc.ReadInt32("D204") == 1)
                {
                    plc.Write("D204", 0);
                    LogInfo1("数据读取中。。。。。", true);
                    break;
                }
            }
        }
        #endregion

        #region//与plcconnect
        /// <summary>
        /// plc连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void Mytime_Tick(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        bool a = plc.ReadBool("W70.00");


        //        if (a != true)
        //        {
        //            PlcConnectTextbox.BackColor = Color.Red;
        //        }
        //        else
        //        {
        //            PlcConnectTextbox.BackColor = Color.Lime;
        //        }

        //    }
        //    catch
        //    {
        //        PlcConnectTextbox.BackColor = Color.Red;
        //    }
        //    if (PlcConnectTextbox.BackColor == Color.Lime)
        //    {

        //    }
        //    else
        //    {
        //        Invoke(new Action(() =>
        //        {
        //            LogInfo1("PLC通讯异常，请检查线路连接！");
        //        }));
        //    }
        //}
        private Color lastColor = Color.Red; // 记录上次状态
        private bool isPlcConnected;
        private async void Mytime_Tick2(object sender, EventArgs e)
        {
            try
            {
                bool success = await Task.Run(() =>
                {
                    return plc.TryReadBool("W70.00", out isPlcConnected);
                });

                Color newColor = success && isPlcConnected ? Color.Lime : Color.Red;

                // 仅在颜色变化时更新 UI
                if (lastColor != newColor)
                {
                    lastColor = newColor;
                    Invoke(new Action(() =>
                    {
                        PlcConnectTextbox.BackColor = newColor;
                        PlcConnectTextbox.Refresh(); // 强制刷新 UI
                    }));
                }

                // 连接异常时，保证 UI 显示红色并记录日志
                if (!success || !isPlcConnected)
                {
                    Invoke(new Action(() =>
                    {
                        LogInfo1("PLC通讯异常，请检查线路连接！",false);
                        PlcConnectTextbox.BackColor = Color.Red; // 确保颜色为红色
                        PlcConnectTextbox.Refresh();
                    }));
                }
            }
            catch (Exception ex)
            {
                lastColor = Color.Red;
                isPlcConnected = false; // 确保变量被正确赋值

                Invoke(new Action(() =>
                {
                    PlcConnectTextbox.BackColor = Color.Red; // 发生异常时颜色必须为红色
                    PlcConnectTextbox.Refresh(); // 强制刷新 UI
                    LogInfo1($"PLC通讯异常: {ex.Message}",false);
                }));
            }
        }







        #endregion
        #region//统计时间
        private async Task Statisticaltime()
        {
            try
            {
                string classText = "";
                this.Invoke(new MethodInvoker(() =>
                {
                    classText = Class_comboBox.Text;
                }));
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string nextDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                string ageDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                int hour = DateTime.Now.Hour;
                string startTime, endTime;
                if (classText == "DAY")
                {
                    TIME_label.Text = $"{currentDate} 8:00 - 20:00";
                    TIME_label.ForeColor = Color.Green;  // 早班用绿色
                    startTime = $"{currentDate} 08:00";
                    endTime = $"{currentDate} 20:00";

                }
                else if (hour >= 0 && hour < 8)
                {
                    TIME_label.Text = $"{ageDate} 20:00 - {currentDate} 08:00";
                    TIME_label.ForeColor = Color.Red;
                    startTime = $"{ageDate} 20:00";
                    endTime = $"{currentDate} 08:00";
                }
                else
                {
                    // 20:00 - 24:00 显示当天的夜班时间
                    TIME_label.Text = $"{currentDate} 20:00 - {nextDate} 08:00";
                    TIME_label.ForeColor = Color.Red;
                    startTime = $"{currentDate} 20:00";
                    endTime = $"{nextDate} 08:00";
                }
                OstestSql osyild = new OstestSql();
                var (totalCount, failCount) = await osyild.QueryYieldAsync(startTime, endTime);
                double yieldRate = totalCount > 0 ? ((double)(totalCount - failCount) / totalCount) * 100 : 0;
                this.Invoke(new MethodInvoker(delegate
                {
                    Numberofinputs_result_label.Text = totalCount.ToString();
                    Numberofdefects_RESULT_label.Text = failCount.ToString();
                    yield_RESULT_label.Text = yieldRate.ToString("F2") + "%";
                }));
            }
            catch (Exception e) {
                LogInfo1(e.Message,false);
            }
        }

        private async void Class_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            await Statisticaltime();
        }
        #region//复位
        private async void Button1_Click(object sender, EventArgs e)
        {
            ExecuteTask();
        }

        private void ExecuteTask()
        {
            try
            {
                // ✅ 如果信号量未释放，手动释放一次
                if (semaphore.CurrentCount == 0)
                {
                    semaphore.Release();
                }
                StartTask();
                signal = true;
                isScanning = false; // ✅ 恢复状态
                lastScannedCode = ""; // ✅ 清除，允许再次扫码同一个码
            }
            catch (Exception ex)
            {

                LogInfo1(ex.Message, false);
            }
        }
        private void CheckD22(object sender, EventArgs e)
        {
            try
            {
                int d22Value = plc.ReadInt32("D22");

                if (d22Value == 1)
                {
                    ExecuteTask(); // 执行任务
                    plc.Write("D22", 0); // 清除触发信号
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取或写入失败: {ex.Message}");
            }
        }
        #endregion
        //private async void button1_Click(object sender, EventArgs e)
        //{

        //    await Task.Run(()=> {
        //        try
        //        {
        //            Ostest testOs = new Ostest();
        //            testOs.WorkShift = "TEXT";
        //            testOs.JobNo = "TEXT";
        //            testOs.CreateUser = "TEXT";
        //            testOs.Result = "TEXT";
        //            testOs.WorkOrder = "TEXT";
        //            testOs.Equipment = "TEXT";
        //            testOs.Line = "TEXT";
        //            testOs.CreateDate =DateTime.Now;
        //            testOs.DelFlag = "0";
        //            OstestSql valuesql = new OstestSql();
        //            ShowSql(testOs);
        //            valuesql.insertvalue(testOs);

        //        }
        //        catch (Exception EX)
        //        {

        //            LogInfo1(EX.Message);
        //        }
        //    });


        //}
        //public void ShowSql(Ostest rivet)
        //{

        //    String sql = "insert into BSFC_SENSORCABLE_TESTDETAIL_OS( WorkOrder, JobNo, Equipment, Result,Line,WorkShift ,CreateDate,CreateUser,DelFlag)values" +
        //    "('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')";

        //    sql = string.Format(sql, rivet.WorkOrder, rivet.JobNo, rivet.Equipment, rivet.Result, rivet.Line, rivet.WorkShift, rivet.CreateDate, rivet.CreateUser, rivet.DelFlag);
        //    File.AppendAllText(@"./main.txt",sql);
        //}
        #endregion

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("确定是否退出", "温馨提升", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result == DialogResult.OK)
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
