using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Service.Application;

public static class ConfigureService
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

        }); 
    }
}