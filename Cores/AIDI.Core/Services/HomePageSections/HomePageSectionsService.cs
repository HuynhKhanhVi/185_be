using AIDI.Dapper.Interfaces;
using AIDI.JS.Websites.HomePages;
using AIDI.Model.Databases.HomePageSections;
using Dapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.HomePageSections
{
    public interface IHomePageSectionsService
    {
        bool Update(string sectionKey, string content, bool isVisible, string userId);
        bool UpdateMultiple(List<HomePage> homes, string userId);

        List<HomePageSectionsModel> GetHomePage();

        HomePageSectionsModel GetBySectionKey(string sectionKey);

        List<string> GetAllSectionKey();
    }
    public class HomePageSectionsService : IHomePageSectionsService
    {
        private readonly ICore2Context _iCore2Context;
        public HomePageSectionsService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool Update(string sectionKey, string content, bool isVisible, string userId) 
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE HomePageSections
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

        public bool UpdateMultiple(List<HomePage> homes, string userId)
        {
            string json = JsonConvert.SerializeObject(homes);
            var parameters = new DynamicParameters();
            parameters.Add("@json", json);
            parameters.Add("@UserId", userId);
            parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _iCore2Context.Execute("SP_UpdateHomePageSections_JSON", parameters, commandType: CommandType.StoredProcedure);

            int row = parameters.Get<int>("@RowsAffected");

            return row > 0;
        }

        public List<HomePageSectionsModel> GetHomePage()
        {
            List<HomePageSectionsModel> data = _iCore2Context.Query<HomePageSectionsModel>($@"
                SELECT * FROM HomePageSections ORDER BY OrderIndex
            ").ToList();

            return data;
        }

        public HomePageSectionsModel GetBySectionKey(string sectionKey)
        {
            HomePageSectionsModel data = _iCore2Context.Query<HomePageSectionsModel>($@"
                SELECT * FROM HomePageSections WHERE SectionKey = @SectionKey
            ", new { SectionKey = sectionKey }).FirstOrDefault();

            return data;
        }

        public List<string> GetAllSectionKey()
        {
            List<string> data = _iCore2Context.Query<string>("SELECT SectionKey FROM HomePageSections").ToList();

            return data;
        }
    }
}
