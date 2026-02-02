using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc_OS_Test.Enity;
using System.Data.SqlClient;
namespace Tsc_OS_Test.AllSql
{
    class FoolproofSampleSql
    {
        public String QuerySampleResult(Foolproof_Samples sample)
        {
            Foolproof_Samples FoolproofResult = null;
            String sql = "select Top 1 JobNo , TypeCode from BSFC_POKA_YOKESAMPLE where JobNo ='{0}' AND TypeCode='S'";

            sql = string.Format(sql, sample.JobNo);
            try
            {



                SqlDataReader reader = SqlServerHandler.SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    FoolproofResult = new Foolproof_Samples
                    {
                       
                        JobNo = reader.GetString(0),
                   
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (FoolproofResult==null)
            {
                return "NG"; // 卡站
            }
            else
            {
                return "OK";//直接做
            }

        }
    }
}
