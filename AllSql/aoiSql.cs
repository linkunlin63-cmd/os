using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc_OS_Test.Enity;
using System.Data.SqlClient;
namespace Tsc_OS_Test.AllSql
{
    class aoiSql
    {

        public String QueryAoiResult(aoi aoiVo)
        {
            aoi aoiVoResult = null;
            String sql = "select Top 1 Result,JobNo, ID,WorkOrder from BSFC_SENSORCABLE_TESTDETAIL_TYU_AOI where JobNo ='{0}' order by ID desc";

            sql = string.Format(sql, aoiVo.JobNo);
            try
            {


                SqlDataReader reader = SqlServerHandler.SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    aoiVoResult = new aoi
                    {
                        Result = reader.GetString(0),
                        JobNo = reader.GetString(1),
                        ID = reader.GetInt32(2),
                        WorkOrder = reader.GetString(3)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (aoiVoResult != null && aoiVoResult.Result.Equals("PASS"))
            {
                return aoiVoResult.WorkOrder;
            }
            else
            {
                return "ng";
            }

        }

    }
}
