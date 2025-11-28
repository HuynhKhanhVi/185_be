using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Maintenances;
using System.Data;

namespace AIDI.Core.Services.Maintenances
{
    public interface IMaintenanceLogsService
    {
        bool Create(MaintenanceLogsModel model, IDbTransaction transaction);
    }
    public class MaintenanceLogsService : IMaintenanceLogsService
    {
        private readonly ICore2Context _iCore2Context;
        public MaintenanceLogsService(
            ICore2Context iCore2Context
        ) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(MaintenanceLogsModel model, IDbTransaction transaction)
        {
            int execute = _iCore2Context.ExecuteWithTransaction($@"
                  INSERT INTO MaintenanceLogs
                    (ID, MaintenanceSessionID, Action, UserID, ActionTime)
                    VALUES (@LogID, @SessionID, @Action, @UserID, GETDATE());
            ", new {
                LogID = model.ID,
                SessionID = model.MaintenanceSessionID,
                UserID = model.UserID,
                Action = model.Action,
            }, transaction);

            return execute > 0;
        }
    }
}
