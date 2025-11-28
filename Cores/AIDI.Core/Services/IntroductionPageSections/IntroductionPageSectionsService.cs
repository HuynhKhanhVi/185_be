using AIDI.Dapper.Interfaces;
using AIDI.JS.Websites.IntroductionPages;
using AIDI.Model.Databases.IntroductionPageSections;
using Dapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.IntroductionPageSections
{
    public interface IIntroductionPageSectionService
    {
        bool Update(string sectionKey, string content, bool isVisible, string userId);
        List<IntroductionPageSectionsModel> GetIntroduction();
        IntroductionPageSectionsModel GetIntroductionBySectionKey(string sectionKey);
        bool UpdateMultiple(List<IntroPage> intros, string userId);
        List<string> GetAllSectionKey();
    }
    public class IntroductionPageSectionsService: IIntroductionPageSectionService
    {
        private readonly ICore2Context _iCore2Context;
        public IntroductionPageSectionsService(
            ICore2Context iCore2Context
        ) 
        {
            _iCore2Context = iCore2Context;
        }

        public bool Update(string sectionKey, string content, bool isVisible, string userId)
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE IntroductionPageSections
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

        public List<IntroductionPageSectionsModel> GetIntroduction()
        {
            List<IntroductionPageSectionsModel> data = _iCore2Context.Query<IntroductionPageSectionsModel>($@"
                SELECT * FROM IntroductionPageSections
            ").ToList();

            return data;
        }

        public IntroductionPageSectionsModel GetIntroductionBySectionKey(string sectionKey)
        {
            IntroductionPageSectionsModel data = _iCore2Context.Query<IntroductionPageSectionsModel>($@"
                SELECT * FROM IntroductionPageSections WHERE SectionKey = @SectionKey
            ", new { SectionKey = sectionKey }).FirstOrDefault();

            return data;
        }

        public bool UpdateMultiple(List<IntroPage> intros, string userId)
        {
            string json = JsonConvert.SerializeObject(intros);
            var parameters = new DynamicParameters();
            parameters.Add("@json", json);
            parameters.Add("@UserId", userId);
            parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

            _iCore2Context.Execute("SP_UpdateIntroductionSections_JSON", parameters, commandType: CommandType.StoredProcedure);

            int row = parameters.Get<int>("@RowsAffected");

            return row > 0;
        }

        public List<string> GetAllSectionKey()
        {
            List<string> data = _iCore2Context.Query<string>("SELECT SectionKey FROM IntroductionPageSections").ToList();

            return data;
        }
    }
}