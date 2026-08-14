using API.Extensions;
using API.Filters;
using API.Middlewares;
using Infrastructure.Data;
using Infrastructure.Extensions;
using Infrastructure.Security.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

try
{
    Log.Information("Starting web host");

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
    })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    builder.Services.AddInfrastructureJwtAuthentication(builder.Configuration);
    builder.Services.AddHttpContextAccessor();

    // Required for endpoint and metadata discovery in modern .NET
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddEntityServices();

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<LogActionFilter>();
        options.Filters.Add<ValidationFilter>();
    });

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontendApp", policy =>
        {
            policy.WithOrigins(
                    "http://localhost:3000",
                    "http://localhost:3001",
                    "http://localhost:4200"
                  )
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    });

    var app = builder.Build();

    // --- ROOT CAUSE DIAGNOSTIC TRAP ---
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.Value?.Contains("/swagger/v1/swagger.json") == true)
        {
            try
            {
                await next();
            }
            catch (Exception ex)
            {
                // This will print the exact root cause stack trace to your terminal console!
                Console.WriteLine("\n\n========== SWAGGER GENERATION CRASH ==========");
                Console.WriteLine(ex.ToString());
                Console.WriteLine("==============================================\n\n");
                throw;
            }
        }
        else
        {
            await next();
        }
    });
    // ----------------------------------

    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseMiddleware<ExceptionMiddleware>();

    app.UseHttpsRedirection();

    app.UseCors("AllowFrontendApp");

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}