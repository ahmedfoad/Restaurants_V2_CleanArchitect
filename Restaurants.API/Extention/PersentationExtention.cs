using Microsoft.OpenApi;
using Restaurants.API.Filters;
using Restaurants.API.Middlewares;
using Restaurants.Application.Extentions;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Extentions;
using Restaurants.Infrastructure.Seeders;
using Serilog;

namespace Restaurants.API.Extention;

public static class PersentationExtention
{
    public static void AddPersentation(this WebApplicationBuilder builder)
    {
        // Add services to the container.
     
        builder.Services.AddControllers(o => o.Filters.Add<FluentValidationFilter>());
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });
            // to set token for every endpoint
            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });

        });
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Host.UseSerilog((context, configuration) =>
        {
            configuration.ReadFrom.Configuration(context.Configuration);
        });

    }

    public static async Task UsePersentation(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
        await seeder.Seed();

        // Configure the HTTP request pipeline.
        app.UseSerilogRequestLogging();
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        //app.MapGroup("api/identity")
        //    .WithTags("Identity")
        //    .MapIdentityApi<User>();
        app.UseMiddleware<SlowRequestMiddleware>();
        app.UseMiddleware<ErrorHandlingMiddleware>();

        app.UseAuthorization();
        app.MapControllers();
    }
}
