using Dapper;

namespace Identity.Service.Api;

public class Program
{
    public static Task Main(string[] args)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        return CreateHostBuilder(args).Build().RunAsync();
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder.UseStartup<Startup>();
        });
    }
}