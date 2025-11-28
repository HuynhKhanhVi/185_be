using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Dashboards;
using AIDI.Model.Databases.Dashboards;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.Dashboards
{
    public interface ISettingDashboardService : IEntityService<SettingDashboardsModel>
    {
        List<SettingDashboardsModel> GetSettingDashboards(string RoleID);
        DashboardServiceResult GetReportProductivityByUser(string userId, int viewType);
    }
    public class SettingDashboardService : EntityService<SettingDashboardsModel>, ISettingDashboardService
    {
        private readonly ICore2Context _iCore2Context;

        public SettingDashboardService(IDbConnection db) : base(db) { }
        public SettingDashboardService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public List<SettingDashboardsModel> GetSettingDashboards(string RoleID)
        {
            List<SettingDashboardsModel> data = _iCore2Context.Query<SettingDashboardsModel>($@"
                SELECT 
                    sd.ID,
                    sd.Label,
                    sd.GridCols,
                    (
                        SELECT
                            sdi.ID AS id,
                            sdi.Label AS label,
                            REPLACE(REPLACE(sdi.ComponentKey, CHAR(13), ''), CHAR(10), '') AS component,
                            sdi.ColSpan AS colSpan
                        FROM SettingDashboardItems sdi
                        WHERE sdi.SettingID = sd.ID
                        ORDER BY sdi.OrderIndex
                        FOR JSON PATH
                    ) AS Items
                FROM SettingDashboards sd
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM RoleDashboardItems rdi
                    WHERE rdi.DashboardID = sd.ID
                      AND rdi.RoleID = @RoleID
                      AND rdi.IsVisible = 0
                )
                ORDER BY sd.OrderIndex;
            ", new {RoleID}).ToList();

            return data;
        }

        public DashboardServiceResult GetReportProductivityByUser(string userId, int viewType)
        {
            var multi = _connection.QueryMultiple($@"
                EXEC SP_ReportProductivityByUser @UserId, @Type
            ", new 
            {
                UserId = userId,
                Type = viewType
            });

            var result = new DashboardServiceResult
            {
                data = multi.Read<ProductivityMonthlyJS>(),
                compare = multi.Read<ProductivitySummaryJS>().FirstOrDefault()
            };

            return result;
        }

    }

    public class DashboardServiceResult
    {
        public IEnumerable<ProductivityMonthlyJS> data { get; set; }
        public ProductivitySummaryJS compare { get; set; }
    }
}
