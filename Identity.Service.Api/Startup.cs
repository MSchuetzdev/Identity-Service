using System;
using Identity.Service.Application;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Infrastructure.Common.Interfaces;
using Identity.Service.Infrastructure.Persistence;
using Identity.Service.Infrastructure.Persistence.Person;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

namespace Identity.Service.Api;

public class Startup()
{
    public void ConfigureServices(IServiceCollection services)
    {
        // Add controllers
        services.AddControllers();

        // Add helpers
        services.AddSingleton<ISqlConnectionProvider, SqlConnectionProvider>();

        // Add Repositories
        services.AddSingleton<IPersonsRepository, PersonsRepository>();
        
        // Add DDD 
        services.AddApplication();

        services.AddMediator(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<Startup>();
        });
        
        // Configure Cors settings
        services.AddCors(x =>
        {
            x.AddPolicy("AllowAll", y =>
            {
                y.AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowAnyOrigin()
                    .SetPreflightMaxAge(TimeSpan.FromHours(24));
            });
        });

        // Configure Swagger settings
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Identity.Api",
                Version = "v1"
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseRouting();
        app.UseCors("AllowAll");

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1"));
        }

        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
    }
}