using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.StorageFrame;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.StorageFrame
{
    public interface IStorageFrameService
    {
        Tuple<List<StorageFrameModel>, int> GetStorageFrames(int page = 1, int pageSize = 10, int TypeAward = 0);
    }
    public class StorageFrameService : IStorageFrameService
    {
        private readonly ICore2Context _iCore2Context;

        public StorageFrameService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public Tuple<List<StorageFrameModel>, int> GetStorageFrames(int page = 1, int pageSize = 10, int TypeAward = 0)
        {
            int total = _iCore2Context.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountStorageFrame @TypeAward, @Result OUTPUT; SELECT @Result;", new
            {
                TypeAward
            }).FirstOrDefault();
            List<StorageFrameModel> storageFrames = _iCore2Context.Query<StorageFrameModel>($@"
                EXEC SP_GetListStorageFrame @Page, @PageSize, @TypeAward
            ", new
            {
                Page = page,
                PageSize = pageSize,
                TypeAward
            }).ToList();

            return new Tuple<List<StorageFrameModel>, int>(storageFrames, total);
        }
    }
}