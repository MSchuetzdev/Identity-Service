using Identity.Service.Api.Handlers;
using Identity.Service.Api.Handlers.Interfaces;
using Identity.Service.Api.Helper;
using Identity.Service.Api.Helper.Interfaces;
using Identity.Service.Api.Repositories;
using Identity.Service.Api.Repositories.Interfaces;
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

        // Add Handlers
        services.AddSingleton<IPersonsHandler, PersonsHandler>();

        // Add Repositories
        services.AddSingleton<IPersonsRepository, PersonsRepository>();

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
                Title = "Appointments.Api",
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