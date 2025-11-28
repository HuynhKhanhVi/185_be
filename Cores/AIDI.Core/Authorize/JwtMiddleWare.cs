//using AIDI.Model.Config;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Linq;
//using System.Threading.Tasks;

//public class JwtMiddleWare
//{
//    private readonly RequestDelegate _next;
//    private readonly IAppSettings _appSettings;

//    public JwtMiddleWare(RequestDelegate next, IAppSettings appSettings)
//    {
//        _next = next;
//        _appSettings = appSettings;
//    }

//    public async Task Invoke(HttpContext context)
//    {
//        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

//        if (token != null)
//        {
//            try
//            {
//                // Chỉ log token để debug, không xử lý nó ở đây
//                Console.WriteLine($"Token received: {token}");

//                // KHÔNG xử lý token ở đây vì ASP.NET Core đã xử lý nó
//                // Middleware này chỉ nên thực hiện các kiểm tra bổ sung nếu cần
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error in JwtMiddleware: {ex.Message}");
//            }
//        }

//        await _next(context);
//    }
//}