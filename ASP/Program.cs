namespace ASP;
using Code.Controller;
public class Program
{
    public static void Main(string[] args)
    {
        ProgramTest.Test();
        
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        var app = builder.Build();

        var webSocketOptions = new WebSocketOptions
        {
            KeepAliveInterval = TimeSpan.FromMinutes(2)
        };

        app.UseWebSockets(webSocketOptions);
        //app.MapGet("/", () => "Hello World!");

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.MapControllers();

        app.Run();
    }
}
