using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.SystemConfigs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.SystemConfigs
{
    public interface ISystemConfigServices
    {
        // Define methods for system configuration services here
        SystemConfigModel Get();

        float GetPercentTask(string taskID);
    }
    public class SystemConfigServices : ISystemConfigServices
    {
        private readonly ICore2Context _iCore2Context;
        public SystemConfigServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public SystemConfigModel Get()
        {
            SystemConfigModel systemConfigModel = _iCore2Context.Query<SystemConfigModel>("SELECT * FROM SystemConfig").FirstOrDefault();
            return systemConfigModel;
        }

        public float GetPercentTask(string taskID)
        {
            float percent = 0;

            percent = _iCore2Context.Query<float>(@"CREATE TABLE #PercentResult (
                            TaskID UNIQUEIDENTIFIER,
                            TotalMinutes INT,
                            RemainingMinutes INT,
                            PercentRemaining DECIMAL(5,2)
                        );

                        INSERT INTO #PercentResult
                        EXEC SP_Helper_Percent_Time_Task @TaskID;

                        SELECT PercentRemaining FROM #PercentResult;

                        DROP TABLE #PercentResult;", new { TaskID = taskID }).FirstOrDefault();

            return percent;
        }
    }
}
