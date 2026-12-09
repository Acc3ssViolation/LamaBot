using Discord.WebSocket;
using LamaBot.Components;
using LamaBot.Database;
using LamaBot.Modules.Audit;
using LamaBot.Modules.Cat;
using LamaBot.Modules.CopyCat;
using LamaBot.Modules.Cron;
using LamaBot.Modules.Hangman;
using LamaBot.Modules.Ping;
using LamaBot.Modules.Quotes;
using LamaBot.Modules.UserCommands;
using LamaBot.Servers;
using LamaBot.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

[assembly:InternalsVisibleTo("LamaBot.Tests")]

namespace LamaBot
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            using var app = CreateAppBuilder(args).Build();

            await app.Services.GetRequiredService<DatabaseStorage>().InitializeAsync();
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            TaskExtensions.Initialize(logger);

            var assembly = Assembly.GetExecutingAssembly();
            var fileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
            var version = fileVersionInfo.ProductVersion ?? "Unknown";
            logger.LogInformation("Version {Version}", version);

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseAuthorization();

            var routeMappers = app.Services.GetServices<IRouteMapper>();
            foreach (var routeMapper in routeMappers)
                routeMapper.Map(app);

            // app.MapControllers();
            
            await app.RunAsync();
        }

        public static WebApplicationBuilder CreateAppBuilder(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.WebHost.UseKestrel(k =>
            {
                k.ListenAnyIP(9000, o =>
                {
                    o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1 | Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
                });
            });

            builder.Services.AddOpenApi(options =>
            {
                // Workaround for https://github.com/dotnet/aspnetcore/issues/65243
                options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;

                // Add the ApiKey auth schema
                options.AddDocumentTransformer(static (document, context, _) =>
                {
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                    document.Components.SecuritySchemes["ApiKey"] = new OpenApiSecurityScheme
                    {
                        Description = "Enter your API key",
                        Type = SecuritySchemeType.ApiKey,
                        In = ParameterLocation.Header,
                        Name = "X-API-Key"
                    };

                    // TODO: Only apply it to operations that need auth
                    // Apply it as a requirement for all operations
                    foreach (var operation in document.Paths.Values.SelectMany(path => path.Operations!))
                    {
                        operation.Value.Security ??= [];
                        operation.Value.Security.Add(new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("ApiKey", document)] = []
                        });
                    }

                    return Task.CompletedTask;
                });
            });
            builder.Services
                .AddSingleton<IApiKeyRepository, ApiKeyRepository>()
                .AddAuthentication()
                .AddScheme<ApiKeyOptions, ApiKeyHandler>("ApiKey", (_) => { });
            builder.Services.AddAuthorization();

            builder.Host
                .UseSystemd()
                .ConfigureAppConfiguration((hostContext, configuration) =>
                {
                    configuration
                        .AddIniFile("config.ini", true)
                        .AddIniFile($"config.{hostContext.HostingEnvironment.EnvironmentName}.ini", true)
                        .AddEnvironmentVariables();
                })
                .ConfigureServices((hostContext, services) => {
                    var discordConfig = new DiscordSocketConfig
                    {
                        UseInteractionSnowflakeDate = false,
                    };
                    services.Configure<DiscordOptions>(hostContext.Configuration.GetSection("Discord"))
                        .AddDatabase(hostContext.Configuration.GetSection("Database"))
                        .AddQuotes()
                        .AddHangman()
                        .AddCronMessages()
                        .AddCopyCat()
                        .AddPing()
                        .AddCat()
                        .AddUserCommands()
                        .AddServerSettings()
                        .AddInteractiveComponents()
                        .AddMemoryCache()
                        .AddAudit()
                        .AddHttpClient()
                        .AddSingleton<HttpClient>()
                        .AddSingleton(discordConfig)
                        .AddSingleton<DiscordSocketClient>()
                        .AddSingleton<DiscordService>()
                        .AddSingleton<IHostedService>(sp => sp.GetRequiredService<DiscordService>())
                        .AddSingleton<IDiscordFacade>(sp => sp.GetRequiredService<DiscordService>())
                        .AddSingleton<DiscordCommandService>()
                        .AddSingleton<IHostedService>(sp => sp.GetRequiredService<DiscordCommandService>())
                        ;
                });
            return builder;
        }
    }
}
