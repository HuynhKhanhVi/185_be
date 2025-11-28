using AIDI.Define;
using AIDI.Model.Systems.ResponseServers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Extensions
{
    public static class ResponseServerExtension
    {
        public static IActionResult Success(this Controller controller, string message = "", object data = null)
        {
            ResponseServerModel responseServerModel = new ResponseServerModel
            {
                Status = (int)ResponseServerStatusCodeConstants.Success,
                Message = string.IsNullOrEmpty(message) ? "Success" : message,
                Data = data
            };

            return controller.Ok(responseServerModel);
        }

        public static IActionResult Success(this Controller controller, ResponseServerModel responseServerModel)
        {
            return controller.Ok(responseServerModel);
        }

        public static IActionResult Failure(this Controller controller, string message = "", object data = null)
        {
            ResponseServerModel responseServerModel = new ResponseServerModel
            {
                Status = (int)ResponseServerStatusCodeConstants.Failure,
                Message = string.IsNullOrEmpty(message) ? "Failure" : message,
                Data = data
            };

            return controller.Ok(responseServerModel);
        }

        public static IActionResult Failure2(this Controller controller, string message = "", object data = null, Dictionary<string, string> errors = null)
        {
            ResponseServerModel responseServerModel = new ResponseServerModel
            {
                Status = (int)ResponseServerStatusCodeConstants.Failure,
                Message = string.IsNullOrEmpty(message) ? "Failure" : message,
                Data = data,
                Errors = errors
            };

            return controller.Ok(responseServerModel);
        }

        public static IActionResult Failure(this Controller controller, ResponseServerModel responseServerModel)
        {
            return controller.Ok(responseServerModel);
        }
    }
}
