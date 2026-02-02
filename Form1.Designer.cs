namespace Tsc_OS_Test
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Information_groupBox = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.MachineName_result_label = new System.Windows.Forms.Label();
            this.LineTSC_result_label = new System.Windows.Forms.Label();
            this.MachineName_label = new System.Windows.Forms.Label();
            this.Clear_button = new System.Windows.Forms.Button();
            this.Sure_button = new System.Windows.Forms.Button();
            this.LineTSC_label = new System.Windows.Forms.Label();
            this.Class_comboBox = new System.Windows.Forms.ComboBox();
            this.Class_label = new System.Windows.Forms.Label();
            this.WorkNumber_textBox = new System.Windows.Forms.TextBox();
            this.WorkNumber_Label = new System.Windows.Forms.Label();
            this.SNInformation_textBox = new System.Windows.Forms.TextBox();
            this.SN_label = new System.Windows.Forms.Label();
            this.RESULT_label = new System.Windows.Forms.Label();
            this.OperatiogroupBox1 = new System.Windows.Forms.GroupBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.PlcConnectlabel = new System.Windows.Forms.Label();
            this.PlcConnectTextbox = new System.Windows.Forms.TextBox();
            this.Yield_groupBox = new System.Windows.Forms.GroupBox();
            this.TimeOut_label = new System.Windows.Forms.Label();
            this.TIME_label = new System.Windows.Forms.Label();
            this.yield_RESULT_label = new System.Windows.Forms.Label();
            this.Numberofdefects_RESULT_label = new System.Windows.Forms.Label();
            this.Numberofinputs_result_label = new System.Windows.Forms.Label();
            this.yield_label = new System.Windows.Forms.Label();
            this.Numberofdefectslabel = new System.Windows.Forms.Label();
            this.Numberofinputs_label = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.combox_Materialnumber = new System.Windows.Forms.ComboBox();
            this.Information_groupBox.SuspendLayout();
            this.OperatiogroupBox1.SuspendLayout();
            this.Yield_groupBox.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Information_groupBox
            // 
            this.Information_groupBox.Controls.Add(this.combox_Materialnumber);
            this.Information_groupBox.Controls.Add(this.label1);
            this.Information_groupBox.Controls.Add(this.MachineName_result_label);
            this.Information_groupBox.Controls.Add(this.LineTSC_result_label);
            this.Information_groupBox.Controls.Add(this.MachineName_label);
            this.Information_groupBox.Controls.Add(this.Clear_button);
            this.Information_groupBox.Controls.Add(this.Sure_button);
            this.Information_groupBox.Controls.Add(this.LineTSC_label);
            this.Information_groupBox.Controls.Add(this.Class_comboBox);
            this.Information_groupBox.Controls.Add(this.Class_label);
            this.Information_groupBox.Controls.Add(this.WorkNumber_textBox);
            this.Information_groupBox.Controls.Add(this.WorkNumber_Label);
            this.Information_groupBox.Location = new System.Drawing.Point(12, 12);
            this.Information_groupBox.Name = "Information_groupBox";
            this.Information_groupBox.Size = new System.Drawing.Size(776, 99);
            this.Information_groupBox.TabIndex = 0;
            this.Information_groupBox.TabStop = false;
            this.Information_groupBox.Text = "信息输入";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(391, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 12;
            this.label1.Text = "料号码：";
            // 
            // MachineName_result_label
            // 
            this.MachineName_result_label.AutoSize = true;
            this.MachineName_result_label.Location = new System.Drawing.Point(582, 62);
            this.MachineName_result_label.Name = "MachineName_result_label";
            this.MachineName_result_label.Size = new System.Drawing.Size(11, 12);
            this.MachineName_result_label.TabIndex = 11;
            this.MachineName_result_label.Text = "0";
            // 
            // LineTSC_result_label
            // 
            this.LineTSC_result_label.AutoSize = true;
            this.LineTSC_result_label.Location = new System.Drawing.Point(559, 27);
            this.LineTSC_result_label.Name = "LineTSC_result_label";
            this.LineTSC_result_label.Size = new System.Drawing.Size(11, 12);
            this.LineTSC_result_label.TabIndex = 10;
            this.LineTSC_result_label.Text = "0";
            // 
            // MachineName_label
            // 
            this.MachineName_label.AutoSize = true;
            this.MachineName_label.Location = new System.Drawing.Point(525, 62);
            this.MachineName_label.Name = "MachineName_label";
            this.MachineName_label.Size = new System.Drawing.Size(65, 12);
            this.MachineName_label.TabIndex = 9;
            this.MachineName_label.Text = "机台名称：";
            // 
            // Clear_button
            // 
            this.Clear_button.BackColor = System.Drawing.Color.Aqua;
            this.Clear_button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Clear_button.Location = new System.Drawing.Point(709, 59);
            this.Clear_button.Name = "Clear_button";
            this.Clear_button.Size = new System.Drawing.Size(58, 35);
            this.Clear_button.TabIndex = 8;
            this.Clear_button.Text = "清空";
            this.Clear_button.UseVisualStyleBackColor = false;
            this.Clear_button.Click += new System.EventHandler(this.Clear_button_Click);
            // 
            // Sure_button
            // 
            this.Sure_button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Sure_button.Cursor = System.Windows.Forms.Cursors.Default;
            this.Sure_button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Sure_button.Location = new System.Drawing.Point(709, 16);
            this.Sure_button.Name = "Sure_button";
            this.Sure_button.Size = new System.Drawing.Size(59, 35);
            this.Sure_button.TabIndex = 7;
            this.Sure_button.Text = "确定";
            this.Sure_button.UseVisualStyleBackColor = false;
            this.Sure_button.Click += new System.EventHandler(this.Sure_button_Click);
            // 
            // LineTSC_label
            // 
            this.LineTSC_label.AutoSize = true;
            this.LineTSC_label.Location = new System.Drawing.Point(527, 27);
            this.LineTSC_label.Name = "LineTSC_label";
            this.LineTSC_label.Size = new System.Drawing.Size(41, 12);
            this.LineTSC_label.TabIndex = 4;
            this.LineTSC_label.Text = "线别：";
            // 
            // Class_comboBox
            // 
            this.Class_comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Class_comboBox.FormattingEnabled = true;
            this.Class_comboBox.Items.AddRange(new object[] {
            "DAY",
            "NIGHT"});
            this.Class_comboBox.Location = new System.Drawing.Point(277, 46);
            this.Class_comboBox.Name = "Class_comboBox";
            this.Class_comboBox.Size = new System.Drawing.Size(95, 20);
            this.Class_comboBox.TabIndex = 3;
            this.Class_comboBox.SelectedIndexChanged += new System.EventHandler(this.Class_comboBox_SelectedIndexChanged);
            // 
            // Class_label
            // 
            this.Class_label.AutoSize = true;
            this.Class_label.Location = new System.Drawing.Point(215, 48);
            this.Class_label.Name = "Class_label";
            this.Class_label.Size = new System.Drawing.Size(41, 12);
            this.Class_label.TabIndex = 2;
            this.Class_label.Text = "班别：";
            // 
            // WorkNumber_textBox
            // 
            this.WorkNumber_textBox.Location = new System.Drawing.Point(54, 45);
            this.WorkNumber_textBox.Name = "WorkNumber_textBox";
            this.WorkNumber_textBox.Size = new System.Drawing.Size(121, 21);
            this.WorkNumber_textBox.TabIndex = 1;
            // 
            // WorkNumber_Label
            // 
            this.WorkNumber_Label.AutoSize = true;
            this.WorkNumber_Label.Location = new System.Drawing.Point(6, 48);
            this.WorkNumber_Label.Name = "WorkNumber_Label";
            this.WorkNumber_Label.Size = new System.Drawing.Size(41, 12);
            this.WorkNumber_Label.TabIndex = 0;
            this.WorkNumber_Label.Text = "工号：";
            // 
            // SNInformation_textBox
            // 
            this.SNInformation_textBox.Location = new System.Drawing.Point(51, 42);
            this.SNInformation_textBox.Multiline = true;
            this.SNInformation_textBox.Name = "SNInformation_textBox";
            this.SNInformation_textBox.Size = new System.Drawing.Size(321, 34);
            this.SNInformation_textBox.TabIndex = 6;
            // 
            // SN_label
            // 
            this.SN_label.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SN_label.Location = new System.Drawing.Point(1, 42);
            this.SN_label.Name = "SN_label";
            this.SN_label.Size = new System.Drawing.Size(44, 34);
            this.SN_label.TabIndex = 5;
            this.SN_label.Text = "SN:";
            // 
            // RESULT_label
            // 
            this.RESULT_label.BackColor = System.Drawing.Color.LightGray;
            this.RESULT_label.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.RESULT_label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RESULT_label.Location = new System.Drawing.Point(378, 17);
            this.RESULT_label.Name = "RESULT_label";
            this.RESULT_label.Size = new System.Drawing.Size(132, 112);
            this.RESULT_label.TabIndex = 10;
            this.RESULT_label.Text = "UTT";
            this.RESULT_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OperatiogroupBox1
            // 
            this.OperatiogroupBox1.Controls.Add(this.listBox1);
            this.OperatiogroupBox1.Location = new System.Drawing.Point(12, 265);
            this.OperatiogroupBox1.Name = "OperatiogroupBox1";
            this.OperatiogroupBox1.Size = new System.Drawing.Size(776, 274);
            this.OperatiogroupBox1.TabIndex = 2;
            this.OperatiogroupBox1.TabStop = false;
            this.OperatiogroupBox1.Text = "运行过程";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(6, 16);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(764, 244);
            this.listBox1.TabIndex = 1;
            this.listBox1.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.ListBox1_DrawItem);
            // 
            // PlcConnectlabel
            // 
            this.PlcConnectlabel.AutoSize = true;
            this.PlcConnectlabel.Location = new System.Drawing.Point(16, 548);
            this.PlcConnectlabel.Name = "PlcConnectlabel";
            this.PlcConnectlabel.Size = new System.Drawing.Size(53, 12);
            this.PlcConnectlabel.TabIndex = 3;
            this.PlcConnectlabel.Text = "PLC网络:";
            // 
            // PlcConnectTextbox
            // 
            this.PlcConnectTextbox.Location = new System.Drawing.Point(66, 543);
            this.PlcConnectTextbox.Name = "PlcConnectTextbox";
            this.PlcConnectTextbox.Size = new System.Drawing.Size(32, 21);
            this.PlcConnectTextbox.TabIndex = 4;
            // 
            // Yield_groupBox
            // 
            this.Yield_groupBox.Controls.Add(this.TimeOut_label);
            this.Yield_groupBox.Controls.Add(this.TIME_label);
            this.Yield_groupBox.Controls.Add(this.yield_RESULT_label);
            this.Yield_groupBox.Controls.Add(this.Numberofdefects_RESULT_label);
            this.Yield_groupBox.Controls.Add(this.Numberofinputs_result_label);
            this.Yield_groupBox.Controls.Add(this.yield_label);
            this.Yield_groupBox.Controls.Add(this.Numberofdefectslabel);
            this.Yield_groupBox.Controls.Add(this.Numberofinputs_label);
            this.Yield_groupBox.Location = new System.Drawing.Point(534, 119);
            this.Yield_groupBox.Name = "Yield_groupBox";
            this.Yield_groupBox.Size = new System.Drawing.Size(254, 140);
            this.Yield_groupBox.TabIndex = 5;
            this.Yield_groupBox.TabStop = false;
            this.Yield_groupBox.Text = "良品率";
            // 
            // TimeOut_label
            // 
            this.TimeOut_label.AutoSize = true;
            this.TimeOut_label.Location = new System.Drawing.Point(6, 101);
            this.TimeOut_label.Name = "TimeOut_label";
            this.TimeOut_label.Size = new System.Drawing.Size(53, 12);
            this.TimeOut_label.TabIndex = 16;
            this.TimeOut_label.Text = "统计时间";
            // 
            // TIME_label
            // 
            this.TIME_label.AutoSize = true;
            this.TIME_label.Location = new System.Drawing.Point(6, 122);
            this.TIME_label.Name = "TIME_label";
            this.TIME_label.Size = new System.Drawing.Size(11, 12);
            this.TIME_label.TabIndex = 15;
            this.TIME_label.Text = "0";
            // 
            // yield_RESULT_label
            // 
            this.yield_RESULT_label.AutoSize = true;
            this.yield_RESULT_label.Location = new System.Drawing.Point(172, 64);
            this.yield_RESULT_label.Name = "yield_RESULT_label";
            this.yield_RESULT_label.Size = new System.Drawing.Size(11, 12);
            this.yield_RESULT_label.TabIndex = 14;
            this.yield_RESULT_label.Text = "0";
            // 
            // Numberofdefects_RESULT_label
            // 
            this.Numberofdefects_RESULT_label.AutoSize = true;
            this.Numberofdefects_RESULT_label.Location = new System.Drawing.Point(87, 64);
            this.Numberofdefects_RESULT_label.Name = "Numberofdefects_RESULT_label";
            this.Numberofdefects_RESULT_label.Size = new System.Drawing.Size(11, 12);
            this.Numberofdefects_RESULT_label.TabIndex = 13;
            this.Numberofdefects_RESULT_label.Text = "0";
            // 
            // Numberofinputs_result_label
            // 
            this.Numberofinputs_result_label.AutoSize = true;
            this.Numberofinputs_result_label.Location = new System.Drawing.Point(87, 24);
            this.Numberofinputs_result_label.Name = "Numberofinputs_result_label";
            this.Numberofinputs_result_label.Size = new System.Drawing.Size(11, 12);
            this.Numberofinputs_result_label.TabIndex = 12;
            this.Numberofinputs_result_label.Text = "0";
            // 
            // yield_label
            // 
            this.yield_label.AutoSize = true;
            this.yield_label.Location = new System.Drawing.Point(168, 20);
            this.yield_label.Name = "yield_label";
            this.yield_label.Size = new System.Drawing.Size(41, 12);
            this.yield_label.TabIndex = 12;
            this.yield_label.Text = "良率：";
            // 
            // Numberofdefectslabel
            // 
            this.Numberofdefectslabel.AutoSize = true;
            this.Numberofdefectslabel.Location = new System.Drawing.Point(6, 64);
            this.Numberofdefectslabel.Name = "Numberofdefectslabel";
            this.Numberofdefectslabel.Size = new System.Drawing.Size(53, 12);
            this.Numberofdefectslabel.TabIndex = 11;
            this.Numberofdefectslabel.Text = "不良数：";
            // 
            // Numberofinputs_label
            // 
            this.Numberofinputs_label.AutoSize = true;
            this.Numberofinputs_label.Location = new System.Drawing.Point(6, 24);
            this.Numberofinputs_label.Name = "Numberofinputs_label";
            this.Numberofinputs_label.Size = new System.Drawing.Size(53, 12);
            this.Numberofinputs_label.TabIndex = 10;
            this.Numberofinputs_label.Text = "投入数：";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.SN_label);
            this.groupBox1.Controls.Add(this.RESULT_label);
            this.groupBox1.Controls.Add(this.SNInformation_textBox);
            this.groupBox1.Location = new System.Drawing.Point(12, 119);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(516, 140);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "结果显示";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Yellow;
            this.button1.Cursor = System.Windows.Forms.Cursors.Default;
            this.button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button1.Location = new System.Drawing.Point(51, 90);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(59, 35);
            this.button1.TabIndex = 12;
            this.button1.Text = "复位";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // combox_Materialnumber
            // 
            this.combox_Materialnumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combox_Materialnumber.FormattingEnabled = true;
            this.combox_Materialnumber.Items.AddRange(new object[] {
            "NA",
            "GB",
            "EU"});
            this.combox_Materialnumber.Location = new System.Drawing.Point(444, 42);
            this.combox_Materialnumber.Name = "combox_Materialnumber";
            this.combox_Materialnumber.Size = new System.Drawing.Size(66, 20);
            this.combox_Materialnumber.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 565);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Yield_groupBox);
            this.Controls.Add(this.PlcConnectTextbox);
            this.Controls.Add(this.PlcConnectlabel);
            this.Controls.Add(this.OperatiogroupBox1);
            this.Controls.Add(this.Information_groupBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "O/S测试机";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.Information_groupBox.ResumeLayout(false);
            this.Information_groupBox.PerformLayout();
            this.OperatiogroupBox1.ResumeLayout(false);
            this.Yield_groupBox.ResumeLayout(false);
            this.Yield_groupBox.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox Information_groupBox;
        private System.Windows.Forms.Button Clear_button;
        private System.Windows.Forms.Button Sure_button;
        private System.Windows.Forms.TextBox SNInformation_textBox;
        private System.Windows.Forms.Label SN_label;
        private System.Windows.Forms.Label LineTSC_label;
        private System.Windows.Forms.ComboBox Class_comboBox;
        private System.Windows.Forms.Label Class_label;
        private System.Windows.Forms.TextBox WorkNumber_textBox;
        private System.Windows.Forms.Label WorkNumber_Label;
        private System.Windows.Forms.GroupBox OperatiogroupBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label PlcConnectlabel;
        private System.Windows.Forms.TextBox PlcConnectTextbox;
        private System.Windows.Forms.Label MachineName_label;
        private System.Windows.Forms.GroupBox Yield_groupBox;
        private System.Windows.Forms.Label LineTSC_result_label;
        private System.Windows.Forms.Label yield_label;
        private System.Windows.Forms.Label Numberofdefectslabel;
        private System.Windows.Forms.Label Numberofinputs_label;
        private System.Windows.Forms.Label MachineName_result_label;
        private System.Windows.Forms.Label yield_RESULT_label;
        private System.Windows.Forms.Label Numberofdefects_RESULT_label;
        private System.Windows.Forms.Label Numberofinputs_result_label;
        private System.Windows.Forms.Label RESULT_label;
        private System.Windows.Forms.Label TIME_label;
        private System.Windows.Forms.Label TimeOut_label;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combox_Materialnumber;
    }
}

