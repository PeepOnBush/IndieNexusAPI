using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using IndieNexusAPI.Model;
using System.Diagnostics;

namespace IndieNexusAPI.Middleware
{
    public class BanStatusMiddleware
    {
        private readonly RequestDelegate _next;

        public BanStatusMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Debug.WriteLine("➡ BanStatusMiddleware invoked");
            // Lấy UserManager thông qua IServiceProvider
            var userManager = context.RequestServices.GetRequiredService<UserManager<User>>();

            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userName = context.User.FindFirst(ClaimTypes.Name)?.Value;
                Debug.WriteLine("User name ne: " + userName);
                if (!string.IsNullOrEmpty(userName))
                {
                    var user = await userManager.FindByNameAsync(userName);

                    if (user.IsBanned == true)
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsync("You are banned from this system.");
                        return;
                    }
                }
            }
            await _next(context);
        }
    }
}
