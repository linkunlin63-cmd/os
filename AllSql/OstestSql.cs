using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using Tsc_OS_Test.Enity;
using System.IO;

namespace Tsc_OS_Test.AllSql
{
    class OstestSql
    {

        public string insertvalue(Ostest rivet)
        {
           
                String sql = "insert into BSFC_SENSORCABLE_TESTDETAIL_OS( WorkOrder, JobNo, Equipment, Result,Line,WorkShift ,CreateDate,CreateUser,DelFlag)values" +
                "('{0}','{1}','{2}','{3}','{4}','{5}',getdate(),'{6}','{7}')";

                sql = string.Format(sql, rivet.WorkOrder, rivet.JobNo, rivet.Equipment, rivet.Result, rivet.Line, rivet.WorkShift, rivet.CreateUser,rivet.DelFlag);

                //File.AppendAllText(@"./main.txt", sql);
                int count = SqlServerHandler.SqlServerHandler.Update(sql);

                if (count != 0)
                {
                    return "数据上传成功";
                }
                else
                {
                    return "数据上传失败";
                }
            
         
        }
        public String QueryRMGResult(Ostest rivet)
        {
            Ostest OstestResult = null;
            String sql = "select Top 1 Result,JobNo, JobID,WorkOrder from BSFC_SENSORCABLE_TESTDETAIL_OS where JobNo ='{0}' order by JobID desc";

            sql = string.Format(sql, rivet.JobNo);
            try
            {

                SqlDataReader reader = SqlServerHandler.SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    OstestResult = new Ostest
                    {
                        Result = reader.GetString(0),
                        JobNo = reader.GetString(1),
                        JobID = reader.GetInt32(2),
                        WorkOrder = reader.GetString(3)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (OstestResult == null)
            {
                return "ok";
            }
            else if (OstestResult.Result.Equals("FAIL"))
            {
                return rivet.JobNo + " 在本站已锁定";
            }
            else
            {
                return rivet.JobNo + " 在本站已通过";
            }

        }
        public async Task<(int totalCount, int failCount)> QueryYieldAsync(string dateStart, string dateEnd)
        {
            int totalCount = 0;
            int failCount = 0;
            //String sql = "SELECT COUNT(*) AS Total_Count" +","+
            //    "SUM(CASE WHEN Result = 'FAIL' THEN 1 ELSE 0 END) AS Fail_Count" +
            //    " FROM BSFC_SENSORCABLE_TESTDETAIL_OS where CreateDate Between '{0}' AND '{1}'";
            //String sql = "SELECT COUNT(DISTINCT JobNo) AS Total_Count" +
            // ", COUNT(DISTINCT CASE WHEN Result = 'FAIL' THEN 1 ELSE 0 END) AS Fail_Count" +
            // " FROM BSFC_SENSORCABLE_TESTDETAIL_OS " +
            // " WHERE CreateDate BETWEEN '{0}' AND '{1}'";
            String sql = "SELECT " +
             "  COUNT(DISTINCT JobNo) AS Total_Count, " +
             "  COUNT(DISTINCT CASE WHEN Result = 'FAIL' THEN JobNo ELSE NULL END) AS Fail_Count " +
             "FROM BSFC_SENSORCABLE_TESTDETAIL_OS " +
             "WHERE CreateDate BETWEEN '{0}' AND '{1}'";

            sql = string.Format(sql, dateStart, dateEnd);
            try
            {

                SqlDataReader reader = SqlServerHandler.SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    totalCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    failCount = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }
            return (totalCount, failCount);
        }
    }
    
}
