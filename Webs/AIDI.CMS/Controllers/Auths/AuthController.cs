using AIDI.CMS.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helper;
using AIDI.JS.Auths;
using AIDI.Model.Config;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace AIDI.CMS.Controllers.Auths
{
    public class AuthController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
    }
}
