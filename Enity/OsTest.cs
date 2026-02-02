using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsc_OS_Test.Enity
{
    public class Ostest
    {

        public int JobID { get; set; }//流水号
        public string WorkOrder { get; set; }//工单
        public string JobNo { get; set; }//线束条码
        public string Result { get; set; }//总结果
     
        public string Equipment { get; set; }//机台名称
        public string Line { get; set; }//线别
        public DateTime CreateDate { get; set; }//时间
        public string CreateUser { get; set; }//创立人ID
        public string DelFlag { get; set; }//标记位是否有效
        public string WorkShift { get; set; }//班别
    }
}
