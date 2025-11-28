using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.TaskDepartments;
using Dapper;

namespace AIDI.Core.Services.TaskDepartmentService
{
    public interface ITaskDepartmentService : IEntityService<TaskDepartments>
    {
        string Create(TaskDepartmentModel taskUserModel);

        bool Delete(string id, string taskId);

        bool DeleteByTaskId(string taskId);

        IEnumerable<TaskDepartments> GetByTaskId(string taskId);

        DepartmentModel GetDepartment_IsPOAD(List<string> ids);

        bool CheckIsPOAD(string id);

        bool CheckIsDirect(string id);

        string GetUserIDLeadIsPOAD();

        List<string> GetListIDLeadOfDepartment(string departmentID);
    }
    public class TaskDepartmentService : EntityService<TaskDepartments>, ITaskDepartmentService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public TaskDepartmentService() { }

        public TaskDepartmentService(IDbConnection db) : base(db) { }

        public TaskDepartmentService(ICacheService iCacheService, ICore2Context core2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = core2Context;
        }


        public string Create(TaskDepartmentModel taskDepartment)
        {
            string id = string.IsNullOrEmpty(taskDepartment.ID) ? Guid.NewGuid().ToString() : taskDepartment.ID;

            int execute = _connection.Execute("INSERT INTO TaskDepartments (ID, DepartmentID, TaskID, CreatedBy) " +
                "VALUES (@ID, @DepartmentID, @TaskID, @CreatedBy)", new
                {
                    ID = id,
                    DepartmentID = taskDepartment.DepartmentID,
                    TaskID = taskDepartment.TaskID,
                    CreatedBy = taskDepartment.CreatedBy
                });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskDepartments SET IsDeleted = 1 WHERE ID = @ID AND TaskID = @TaskId", new
            {
                ID = id,
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public bool DeleteByTaskId(string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskDepartments SET IsDeleted = 1 TaskID = @TaskId", new
            {
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public IEnumerable<TaskDepartments> GetByTaskId(string taskId)
        {
            IEnumerable<TaskDepartments> taskUser = _connection.Query<TaskDepartments>("SELECT * FROM TaskDepartments WHERE TaskID = @TaskId AND ISNULL(IsDeleted,0) = 0", new
            {
                TaskId = taskId
            });

            return taskUser;
        }

        public DepartmentModel GetDepartment_IsPOAD(List<string> ids)
        {
            return _iCore2Context.Query<DepartmentModel>(@"select * from Departments where IsPOAD = 1 and ID in @Ids", new { Ids = ids }).FirstOrDefault();
        }

        public bool CheckIsPOAD(string id)
        {
            return _iCore2Context.Query<int>(@"select 1 from Departments where ID = @ID and IsPOAD = 1", new { ID = id }).FirstOrDefault() > 0;
        }

        public string GetUserIDLeadIsPOAD()
        {
            var userId = _iCore2Context.Query<string>(@"select top 1 U.ID from UserConcurrentlies UC
                    left join Users U on U.ID = UC.UserID
                    left join Roles R on R.iD = UC.RoleID and isnull(R.IsDeleted, 0) = 0
                    left join Departments D on D.ID = uC.DepartmentID  
                    where D.IsPOAD = 1 and R.CanAssignTask = 1  and ISNULL(U.IsDeleted, 0) = 0 AND U.[Status] = 1").FirstOrDefault();
                                return userId ?? string.Empty;
        }

        public List<string> GetListIDLeadOfDepartment(string departmentID)
        {
            return _iCore2Context.Query<string>(@"select U.ID from UserConcurrentlies UC
                                left join Roles R on UC.RoleID = R.ID
                                left join Users U on UC.UserID = u.ID
                                where R.CanAssignTask = 1 and UC.DepartmentID  = @DepartmentID and Isnull(R.IsDeleted,0) = 0
                                and isnull(u.IsDeleted, 0) = 0", new { DepartmentID = departmentID }).ToList();
        }

        public bool CheckIsDirect(string id)
        {
            return _iCore2Context.Query<int>(@"
            select 1 from UserConcurrentlies uc
                left join Roles r on R.id = uc.RoleID
                left join Users u on u.id = uc.UserID and isnull(u.IsDeleted, 0) = 0 
                where uc.UserID = @ID and r.IsDirector = 1",
            new { ID = id }).FirstOrDefault() > 0;
        }
    }
}
