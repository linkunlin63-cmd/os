using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsc_OS_Test.Enity
{
    class aoi
    {
        public int ID { get; set; }
        public string WorkOrder { get; set; }
        public string JobNo { get; set; }
        public string Result { get; set; }
        public string FilePath { get; set; }
        public string StationID { get; set; }
        public string Equipment { get; set; }
        public string Line { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string DelFlag { get; set; }
        public string WorkShift { get; set; }

        //public string FilePath { get; set; }
        //public string StationID { get; set; }

    }
}

