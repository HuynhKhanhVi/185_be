using AIDI.API.Controllers.CMSs;
using AIDI.Core.SignalR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace AIDI.API.Controllers
{
    public class TestController : CMSController
    {
        private ISignalRHelperService _signalrHub;
        public TestController(IHttpContextAccessor accessor,
            ISignalRHelperService signalrHub
            ) : base(accessor)
        {
            _signalrHub = signalrHub;
        }
        [HttpGet]
        public async Task<IActionResult> TestSignalR()
        {
            //await _signalrHub.Clients.All.BroadcastMessage("Test SignalR message from TestController");

            await _signalrHub.SendMessage("3156c8cf-6b66-491f-b933-8a36dd6145e8", "Alo Alo");
            //Clients.Client("3156c8cf-6b66-491f-b933-8a36dd6145e8").BroadcastMessage("ALOLO");

            await _signalrHub.SendNotification(["df51690d-2c20-4b58-b87a-f9fbfacb1c5d", "e01cb7b9-d720-4391-87ed-19d1344b5a2f"], "Message Form noti");
            return Ok("SignalR message sent successfully.");
        }
    }
}
