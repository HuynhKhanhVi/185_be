using AIDI.Dapper.Interfaces;
using AIDI.JS.Websites.Configs;
using AIDI.Model.Databases.ConfigPageSections;
using Dapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ConfigPageSections
{
    public interface IConfigPageSectionsService
    {
        bool Update(string sectionKey, string content, bool isVisible, string userId);
        bool UpdateMultiple(List<ConfigPage> configs, string userId);

        List<ConfigPageSectionsModel> GetConfigPage();

        ConfigPageSectionsModel GetBySectionKey(string sectionKey);

        List<string> GetAllSectionKey();
    }
    public class ConfigPageSectionsService : IConfigPageSectionsService
    {
        private readonly ICore2Context _iCore2Context;
        public ConfigPageSectionsService(
            ICore2Context iCore2Context
        )
        {
            _iCore2Context = iCore2Context;
        }

        public List<string> GetAllSectionKey()
        {
            List<string> data = _iCore2Context.Query<string>("SELECT SectionKey FROM ConfigPageSections").ToList();

            return data;
        }

        public ConfigPageSectionsModel GetBySectionKey(string sectionKey)
        {
            ConfigPageSectionsModel data = _iCore2Context.Query<ConfigPageSectionsModel>($@"
                SELECT * FROM ConfigPageSections WHERE SectionKey = @SectionKey
            ", new { SectionKey = sectionKey }).FirstOrDefault();

            return data;
        }

        public List<ConfigPageSectionsModel> GetConfigPage()
        {
            List<ConfigPageSectionsModel> data = _iCore2Context.Query<ConfigPageSectionsModel>($@" SELECT * FROM ConfigPageSections ORDER BY OrderIndex ").ToList();

            return data;
        }

        public bool Update(string sectionKey, string content, bool isVisible, string userId)
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE ConfigPageSections
                SET 
                    IsVisible = ISNULL(@IsVisible, IsVisible),
                    Content   = CASE WHEN @Content IS NOT NULL THEN @Content ELSE Content END,
                    UpdatedBy = @UserId,
                    UpdatedDate = GETDATE()
                WHERE SectionKey = @SectionKey;
            ", new
            {
                IsVisible = isVisible,
                Content = content,
                SectionKey = sectionKey,
                UserId = userId,
            });

            return exec > 0;
        }

        public bool UpdateMultiple(List<ConfigPage> configs, string userId)
        {
            string json = JsonConvert.SerializeObject(configs);
            var parameters = new DynamicParameters();
            parameters.Add("@json", json);
            parameters.Add("@UserId", userId);
            parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _iCore2Context.Execute("SP_UpdateConfigPageSections_JSON", parameters, commandType: CommandType.StoredProcedure);

            int row = parameters.Get<int>("@RowsAffected");

            return row > 0;
        }
    }
}
