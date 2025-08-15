using Microsoft.AspNetCore.Mvc;

namespace API.Middlewares;

public class IpMiddleware
{
    private readonly RequestDelegate _next;

    public IpMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress;
        
        if(ip.ToString() != "0.0.0.1")
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest; //400

            await context.Response.WriteAsync("Ip not registered!");

            Console.WriteLine("Ip not registered!");
            return;
        }


        await _next(context);
    }

}
