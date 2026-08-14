using API.Filters;
using Application.Abstractions;
using Application.Repositories;
using Application.Services;
using Infrastructure.Persistence.UnitOfWork;
using Infrastructure.Repositories;
using Infrastructure.Services;

namespace API.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddEntityServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddScoped<LogActionFilter>();
            services.AddScoped<ValidationFilter>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ILabTestResultService, LabTestResultService>();
            services.AddHttpClient<IWeatherService, WeatherService>();
            services.AddScoped<IPdfReportService, PdfReportService>();

            services.AddSwaggerGen(options =>
            {
                // Prevents schema collision conflicts between Domain entities and Application DTOs
                options.CustomSchemaIds(type => type.FullName);

                var xmlFile = "API.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }

                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: 'Authorization: Bearer {token}'",
                    Name = "Authorization",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer"
                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }});
            });

            return services;
        }
    }
}