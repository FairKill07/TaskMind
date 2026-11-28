using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaskMind.API.Services;
using TaskMind.Application;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Infrastructure;

namespace TaskMind.API;

public class Startup
{
    public IConfiguration Configuration { get; }
    public IWebHostEnvironment Environment { get; }

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        Configuration = configuration;
        Environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Controllers
        services.AddHttpClient("TaskBreakdown", client =>
            client.Timeout = TimeSpan.FromSeconds(45));
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.WriteIndented = Environment.IsDevelopment();
            });

        // API Explorer
        services.AddEndpointsApiExplorer();

        // Swagger
        ConfigureSwagger(services);

        // HTTP Context
        services.AddHttpContextAccessor();
        services.AddScoped<TaskMind.API.Services.PlannerScheduling>();

        // Current User Service
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Application and Infrastructure layers
        services.AddApplication();
        services.AddInfrastructure(Configuration);

        // Authentication & Authorization
        ConfigureAuthentication(services);
        services.AddAuthorization();

        // CORS
        ConfigureCors(services);

        // Health Checks
        services.AddHealthChecks();

        // Response Compression
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });
    }

    public void Configure(IApplicationBuilder app)
    {
        // Global Exception Handler
        ConfigureExceptionHandler(app);

        // Swagger (доступен всегда для удобства тестирования)
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskMind API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "TaskMind API Documentation";
            options.DefaultModelsExpandDepth(2);
            options.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Example);
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.EnableTryItOutByDefault();
        });

        // HTTPS Redirect (отключается в Docker через конфигурацию)
        if (Configuration.GetValue<bool>("UseHttpsRedirection", true))
        {
            app.UseHttpsRedirection();
        }

        // Response Compression
        app.UseResponseCompression();

        // Routing
        app.UseRouting();

        // CORS
        app.UseCors("DefaultPolicy");

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Endpoints
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapHealthChecks("/health");
            endpoints.MapGet("/", () => Results.Redirect("/swagger"));
        });
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TaskMind API",
                Version = "v1",
                Description = "🚀 RESTful API для управления задачами, календарем и персональной продуктивностью",
                Contact = new OpenApiContact
                {
                    Name = "TaskMind Team",
                    Email = "support@taskmind.com",
                    Url = new Uri("https://github.com/taskmind/api")
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // JWT Security
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme. \n\n" +
                              "Enter 'Bearer' [space] and then your token in the text input below.\n\n" +
                              "Example: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // XML Comments
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Schema Filters
            options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
        });
    }

    private void ConfigureAuthentication(IServiceCollection services)
    {
        var jwtSecretKey = Configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is not configured");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                ValidateIssuer = true,
                ValidIssuer = Configuration["Jwt:Issuer"] ?? "TaskMind",
                ValidateAudience = true,
                ValidAudience = Configuration["Jwt:Audience"] ?? "TaskMind",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception is SecurityTokenExpiredException)
                    {
                        context.Response.Headers.Append("Token-Expired", "true");
                    }
                    return Task.CompletedTask;
                }
            };
        });
    }

    private void ConfigureCors(IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("DefaultPolicy", policy =>
            {
                var allowedOrigins = Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

                if (allowedOrigins != null && allowedOrigins.Length > 0)
                {
                    // Если указаны конкретные origins
                    if (allowedOrigins.Contains("*"))
                    {
                        policy.AllowAnyOrigin()
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    }
                    else
                    {
                        policy.WithOrigins(allowedOrigins)
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials()
                              .SetIsOriginAllowedToAllowWildcardSubdomains();
                    }
                }
                else
                {
                    // По умолчанию для development
                    policy.WithOrigins(
                            "http://localhost:3000",
                            "http://localhost:5173",
                            "http://localhost:5174",
                            "http://localhost:8080"
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                }

                // Expose headers
                policy.WithExposedHeaders("Token-Expired", "X-Pagination");
            });
        });
    }

    private void ConfigureExceptionHandler(IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                var exception = exceptionHandlerPathFeature?.Error;

                var isDevelopment = Environment.IsDevelopment();

                var response = new
                {
                    error = "An error occurred while processing your request.",
                    message = isDevelopment ? exception?.Message : "Internal Server Error",
                    stackTrace = isDevelopment ? exception?.StackTrace : null,
                    timestamp = DateTime.UtcNow
                };

                await context.Response.WriteAsJsonAsync(response);

                // Log the exception (можно добавить ILogger)
                Console.WriteLine($"[ERROR] {exception?.Message}");
                if (isDevelopment)
                {
                    Console.WriteLine(exception?.StackTrace);
                }
            });
        });
    }
}
