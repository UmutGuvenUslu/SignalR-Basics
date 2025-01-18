using Microsoft.AspNetCore.SignalR;
using SignalRBasics_Server.Hubs;

namespace SignalRBasics_Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCors(options=>options.AddDefaultPolicy(policy=>policy.AllowAnyHeader()
                   .AllowAnyHeader()
                   .AllowCredentials()
                   .SetIsOriginAllowed(origin=>true)
                   .AllowAnyMethod()
            ));
            builder.Services.AddSignalR();

            var app = builder.Build();

            app.UseCors();



            app.UseRouting();
                
             app.UseEndpoints(endpoints =>
            {
             endpoints.MapHub<ChatHub>("/chathub");
            });

          


            app.Run();
        }
    }
}
