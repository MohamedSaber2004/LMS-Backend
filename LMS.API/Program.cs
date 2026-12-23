using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using AspNetCoreRateLimit;
using LMS.API.Middlewares;
using LMS.API.Hangfire;
using LMS.API.Services;
using LMS.API.Swagger;
using LMS.Application;
using LMS.Application.Common.Converters;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Common.Options;
using LMS.Application.Features.Conversations.Hubs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Infrastructure;
using LMS.Persistence;
using LMS.Persistence.Seeding;
using LMS.Persistence.Seeding.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using NET_Tracker.Controllers;
using NET_Tracker.Extensions;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;
using System.Reflection;

namespace LMS.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                await RunApp(args);
            }
            catch (HostAbortedException) when (EF.IsDesignTime)
            {
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "LMS API failed to start.");
                TryWriteStartupError(ex);
                
                throw;

            }
            finally
            {
                Log.CloseAndFlush();
            }

        }

        private static void TryWriteStartupError(Exception ex)
        {
            try
            {
                var logsPath = Path.Combine(AppContext.BaseDirectory, "Logs");
                Directory.CreateDirectory(logsPath);
                File.AppendAllText(Path.Combine(logsPath, "startup-error.txt"),
                    $"{DateTime.UtcNow:O} {ex}\n\n");
            }
            catch
            {

            }
        }

        private static async Task RunApp(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var env = builder.Environment;

            Directory.SetCurrentDirectory(env.ContentRootPath);
            var logsPath = Path.Combine(env.ContentRootPath, "Logs");
            if (!Directory.Exists(logsPath))
            {
                Directory.CreateDirectory(logsPath);
            }

            Serilog.Debugging.SelfLog.Enable(msg =>
            {
                try
                {
                    File.AppendAllText(Path.Combine(logsPath, "serilog-selflog.txt"), $"{DateTime.UtcNow:O} {msg}\n");
                }
                catch { }
            });

            builder.Configuration.Sources.Clear();
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);


            JsonLocalizationProvider.Initialize(env.ContentRootPath);

            if (env.IsDevelopment() || env.EnvironmentName == "Test")
            {
                var appAssembly = Assembly.Load(new AssemblyName(env.ApplicationName));
                if (appAssembly != null) builder.Configuration.AddUserSecrets(appAssembly, optional: true);
            }

            

            var logFilePath = Path.Combine(logsPath, "log-.txt");

            builder.Configuration.AddEnvironmentVariables().AddCommandLine(args);
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    path: logFilePath,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 31,
                    shared: true,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .ReadFrom.Configuration(builder.Configuration)
                .CreateBootstrapLogger();

            builder.Host.UseSerilog((context, services, configuration) => configuration
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    path: logFilePath,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 31,
                    shared: true,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services));

            builder.Services.AddApplication(builder.Configuration);
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddPersistence(builder.Configuration);

            builder.Services
                .AddSignalR()
                .AddJsonProtocol(options =>
                {
                    options.PayloadSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                    options.PayloadSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All);
                });


            var netTrackerConn = builder.Configuration.GetConnectionString("LMSConnectionString");
            if (string.IsNullOrWhiteSpace(netTrackerConn))
            {
                netTrackerConn = builder.Configuration.GetConnectionString("DefaultConnection");
            }

            var isNetTrackerEnabled = builder.Configuration.GetValue<bool?>("NetTracker:Enabled") ?? true;
            var hasNetTracker = isNetTrackerEnabled && !string.IsNullOrWhiteSpace(netTrackerConn);

            if (hasNetTracker)
            {
                builder.Configuration["ConnectionStrings:DefaultConnection"] ??= netTrackerConn;
                builder.Configuration["NetTracker:Storage:ConnectionString"] ??= netTrackerConn;
                builder.Configuration["NetTracker:Enabled"] = "true";
                builder.Configuration["NetTracker:EnableDashboardUI"] = "true";
                builder.Configuration["NetTracker:AllowRemoteDashboardAccess"] = "true";


                builder.Services.AddNetTracker(builder.Configuration);
                builder.Services.PostConfigure<NET_Tracker.Configuration.HttpLoggingOptions>(options =>
                {
                    options.Enabled = true;
                    options.EnableDashboardUI = true;
                    options.AllowRemoteDashboardAccess = true;
                    options.LogResponseBody = true;
                    options.MaxBodySize = 8192;
                    options.LogSensitiveData = false;
                    options.SensitivePatterns ??= new List<string>();
                    var sensitivePatterns = new[]
                    {
                        "password",
                        "confirmpassword",
                        "token",
                        "refreshtoken",
                        "accesstoken",
                        "otp",
                        "secret",
                        "authorization",
                    };

                    foreach (var pattern in sensitivePatterns)
                    {
                        if (!options.SensitivePatterns.Contains(pattern, StringComparer.OrdinalIgnoreCase))
                        {
                            options.SensitivePatterns.Add(pattern);
                        }
                    }
                    options.ExcludePaths ??= new List<string>();
                    var exclusions = new[]
                    {
                        "/health",
                        "/swagger",
                        "/swagger-custom",
                        "/favicon.ico",
                        "/net-tracker",
                        "/api/Statistics",
                        "/api/HttpTransactions",
                        "/files",
                    };

                    foreach (var path in exclusions)
                    {
                        if (!options.ExcludePaths.Contains(path, StringComparer.OrdinalIgnoreCase))
                        {
                            options.ExcludePaths.Add(path);
                        }
                    }

                    if (options.Retention != null)
                    {
                        options.Retention.DaysToKeep = 7;
                        options.Retention.AutoCleanup = true;
                    }

                    if (options.Performance != null)
                    {
                        options.Performance.UseAsyncLogging = true;
                        options.Performance.EnableCaching = true;
                        options.Performance.MaxQueueSize = 10000;
                    }
                });
            }
            else
            {
                Log.Information("NetTracker is disabled or no connection string configured; skipping NetTracker registration.");
            }



            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentLanguageService, LMS.API.Services.CurrentLanguageService>();
            builder.Services.AddSchedulingJobs(builder.Configuration);

            var corsConfig = builder.Configuration.GetSection("Security:Cors").Get<CorsOptions>();
            var policyName = !string.IsNullOrWhiteSpace(corsConfig?.PolicyName) ? corsConfig.PolicyName : "DefaultPolicy";
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials()
                          .WithExposedHeaders(RequestTimeZoneMiddleware.ResponseHeaderName)
                          .SetPreflightMaxAge(TimeSpan.FromHours(24));
                });
                options.AddPolicy(policyName, policy =>
                {
                    policy.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials()
                          .WithExposedHeaders(RequestTimeZoneMiddleware.ResponseHeaderName)
                          .SetPreflightMaxAge(TimeSpan.FromHours(24));
                });
            });

            builder.Services
                .AddControllersWithViews(options => options.Conventions.Add(new HideNetTrackerControllersConvention()))
                .AddViewLocalization()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new IsoUtcDateTimeConverter());
                    options.JsonSerializerOptions.Converters.Add(new IsoUtcNullableDateTimeConverter());
                    options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All);
                })
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var localizationProvider = context.HttpContext.RequestServices.GetService<ILocalizationProvider>();
                        var culture = context.HttpContext.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
                        if (culture.Contains('-')) culture = culture.Split('-')[0];
                        if (culture.Length > 2) culture = culture.Substring(0, 2);
                        if (culture != "en" && culture != "ar") culture = "en";

                        var message = localizationProvider?.GetLocalizedString(LocalizationKeys.ExceptionMessages.InvalidModelState, culture);

                        var errors = context.ModelState
                            .Where(x => x.Value?.Errors.Count > 0)
                            .ToDictionary(
                                kvp => string.IsNullOrWhiteSpace(kvp.Key) ? "General" : kvp.Key,
                                kvp => kvp.Value!.Errors.Select(e =>
                                    !string.IsNullOrWhiteSpace(e.ErrorMessage)
                                        ? (localizationProvider?.GetLocalizedString(e.ErrorMessage, culture) ?? e.ErrorMessage)
                                        : (localizationProvider?.GetLocalizedString(LocalizationKeys.ExceptionMessages.InvalidModelState, culture) ?? "Invalid value.")
                                ).ToArray()
                            );

                        var response = ApiResponse<object?>.Error(errors, message, StatusCodes.Status400BadRequest);
                        return new BadRequestObjectResult(response);
                    };
                });

            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 4294967295L;
                options.ValueLengthLimit = int.MaxValue;
                options.MultipartHeadersLengthLimit = int.MaxValue;
            });

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 4294967295L;
                options.Limits.KeepAliveTimeout = TimeSpan.FromHours(1);
                options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(30);
                options.Limits.MinRequestBodyDataRate = null;
                options.Limits.MinResponseDataRate = null;
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddRequestDecompression();
            builder.Services.AddMemoryCache();
            builder.Services.AddInMemoryRateLimiting();
            builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
            builder.Services.Configure<IpRateLimitOptions>(options =>
            {
                options.QuotaExceededResponse = new QuotaExceededResponse
                {
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status429TooManyRequests,
                    Content = "{{\"isSuccess\":false,\"message\":\"Too many requests. Please wait a moment before trying again.\",\"statusCode\":429,\"errors\":{{\"General\":[\"Rate limit quota exceeded. Please wait a moment before trying again.\"]}}}}"
                };
            });
            builder.Services.Configure<ClientRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
            builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            }).AddMvc(options =>
            {
                options.Conventions.Controller(typeof(TrackerController)).IsApiVersionNeutral();
                options.Conventions.Controller(typeof(HealthController)).IsApiVersionNeutral();
                options.Conventions.Controller(typeof(HomeController)).IsApiVersionNeutral();
                options.Conventions.Controller(typeof(HttpTransactionsController)).IsApiVersionNeutral();
                options.Conventions.Controller(typeof(StatisticsController)).IsApiVersionNeutral();
            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            builder.Services.AddLocalization();
            builder.Services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[] { new CultureInfo("En") };
                options.DefaultRequestCulture = new RequestCulture("En");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;

                options.RequestCultureProviders = new List<IRequestCultureProvider>
                    {
                        new AcceptLanguageHeaderRequestCultureProvider(),
                        new QueryStringRequestCultureProvider(),
                        new CookieRequestCultureProvider()
                    };
            });

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddAcceptLanguageHeader().AddTimeZoneHeaders().AddDeviceIdHeader().AddDayOfWeekQueryNames().IncludeApiXmlComments().AddJwtBearerSecurity().AddApiResponseExamples();
                options.SupportNonNullableReferenceTypes();
                options.SchemaFilter<RequiredFieldsSchemaFilter>();
                options.DocumentFilter<RequiredFieldsDocumentFilter>();
                options.DocumentFilter<RemoveApiVersionParameterDocumentFilter>();
                options.DocumentFilter<ControllerRoleTagDocumentFilter>();
            });

            builder.Services.AddOptions<SwaggerGenOptions>().Configure<IApiVersionDescriptionProvider>((options, provider) =>
            {
                options.AddVersionedSwaggerDocs(provider);
            });

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<ICurrentLanguageService, CurrentLanguageService>();

            builder.Services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });


            var app = builder.Build();

            var forwardedHeadersOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.All
            };
            forwardedHeadersOptions.KnownNetworks.Clear();
            forwardedHeadersOptions.KnownProxies.Clear();
            app.UseForwardedHeaders(forwardedHeadersOptions);

            app.UseRequestDecompression();

            app.UseSecurityHeaders();

            if (app.Environment.EnvironmentName == "Production")
            {
                app.UseHsts();
            }

            app.UseStaticFiles();

            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new CustomFileProvider(app.Environment.WebRootPath),
                RequestPath = "/files"
            });

            if (hasNetTracker)
            {
                app.UseWhen(context => !context.Request.Path.StartsWithSegments("/swagger")
                                    && !context.Request.Path.StartsWithSegments("/swagger-custom")
                                    && !context.Request.Path.StartsWithSegments("/files")
                                    && !context.Request.Path.StartsWithSegments("/hubs")
                                    && !context.Request.Path.StartsWithSegments("/net-tracker"),
                    subApp => subApp.UseNetTracker(app.Configuration));
            }

            app.UseRequestLocalization();

            app.UseCustomExceptionHandler();

            app.UseRouting();
            app.UseWebSockets();

            var corsSettings = app.Configuration.GetSection("Security:Cors").Get<CorsOptions>();
            var activePolicy = !string.IsNullOrWhiteSpace(corsSettings?.PolicyName) ? corsSettings.PolicyName : "DefaultPolicy";
            app.UseCors(activePolicy);

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseMiddleware<RequestTimeZoneMiddleware>();
            app.UseAuthorization();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.InjectStylesheet("/swagger-custom/response-codes.css");
                c.InjectJavascript("/swagger-custom/response-codes.js");

                var apiVersionDescriptionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
                foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
                {
                    c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName);
                }
            });

            app.MapGet("/", () => Results.Redirect("/swagger/"));

            app.UseWhen(context => !context.Request.Path.StartsWithSegments("/net-tracker"),
                subApp => subApp.UseIpRateLimiting());

            app.MapControllers();
            app.MapHub<ConversationsHub>("/hubs/conversations");
            app.MapHub<LMS.Application.Features.SupportTickets.Hub.SupportTicketHub>("/hubs/support-tickets");
            app.MapHub<LMS.Application.Features.Notifications.Hub.NotificationsHub>("/hubs/notifications");

            if (hasNetTracker)
            {
                app.MapControllerRoute(
                    name: "netTrackerDashboard",
                    pattern: "net-tracker/dashboard",
                    defaults: new { controller = "Tracker", action = "Index" });

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Tracker}/{action=Index}/{id?}");
            }
            else
            {
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            }

            if (hasNetTracker)
            {
                using (var scope = app.Services.CreateScope())
                {
                    var trackerDb = scope.ServiceProvider.GetService<NET_Tracker.Data.ApplicationDbContext>();
                    if (trackerDb != null)
                    {
                        var dbCreator = trackerDb.Database.GetService<IRelationalDatabaseCreator>();
                        try
                        {
                            if (dbCreator is RelationalDatabaseCreator relationalCreator)
                            {
                                if (!await relationalCreator.HasTablesAsync())
                                {
                                    await dbCreator.CreateTablesAsync();
                                    Log.Information("NetTracker HttpTransactions table created successfully.");
                                }
                            }

                            try
                            {
                                await trackerDb.Database.ExecuteSqlRawAsync(@"
                        IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'HttpTransactions')
                        AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_HttpTransactions_Perf' AND object_id = OBJECT_ID('HttpTransactions'))
                        BEGIN
                            CREATE NONCLUSTERED INDEX IX_HttpTransactions_Perf 
                            ON [HttpTransactions] ([Timestamp] DESC) 
                            INCLUDE ([StatusCode], [Method], [DurationMs], [Url]);
                        END");
                            }
                            catch { }
                        }
                        catch (Exception ex)
                        {
                            Log.Warning(ex, "Failed to verify or create NetTracker tables.");
                        }
                    }
                }
            }

            if (args.Contains("--seed"))
            {
                using var scope = app.Services.CreateScope();
                var services = scope.ServiceProvider;
                try
                {
                    var dbContext = services.GetRequiredService<LmsDbContext>();
                    var userManager = services.GetService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetService<RoleManager<IdentityRole<Guid>>>();
                    await BaseSeeder.SeedAllAsync(dbContext, userManager, roleManager);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding the database.");
                }
            }

            if (args.Contains("--seed-help-center"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    await HelpCenterSeeder.SeedHelpCenterAsync(dbContext);
                    Log.Information("Help center seeding finished.");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding the help center.");
                }
            }

            if (args.Contains("--seed-policies"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var rows = await PolicySeeder.SeedAsync(dbContext, CancellationToken.None);

                    Log.Information(
                        "Policy seeding finished: {Rows} policy row(s) written.",
                        rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding policies.");
                }
            }

            if (args.Contains("--seed-package-tiers"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    await PackageTierSeeder.SeedPackageTiersAsync(dbContext);
                    Log.Information("Package tier seeding finished.");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding package tiers.");
                }
            }

            if (args.Contains("--seed-availability"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var scheduling = scope.ServiceProvider.GetRequiredService<IOptions<SchedulingOptions>>().Value;
                    var materializer = scope.ServiceProvider.GetRequiredService<IAvailabilityMaterializationService>();

                    var windows = await InstructorAvailabilitySeeder.SeedAsync(
                        dbContext, scheduling.MinimumBreakMinutes, CancellationToken.None);

                    // The dated rows come from the service the endpoints use, so a seeded pattern becomes days
                    // by the same rule as a pattern an instructor published themselves.
                    var instances = await materializer.MaterializeAllAsync(CancellationToken.None);

                    Log.Information(
                        "Availability seeding finished: {Windows} weekly windows added, {Instances} dated windows written.",
                        windows,
                        instances);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding instructor availability.");
                }
            }

            if (args.Contains("--seed-course-categories"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var rows = await CourseCategorySeeder.SeedAsync(dbContext, CancellationToken.None);

                    Log.Information("Course categories seeding finished: {Rows} rows written.", rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding course categories.");
                }
            }

            if (args.Contains("--seed-courses"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    await CourseCategorySeeder.SeedAsync(dbContext, CancellationToken.None);
                    await SubscriptionPlanSeeder.SeedAsync(dbContext, CancellationToken.None);

                    var report = await CoursesSeeder.SeedAsync(dbContext, CancellationToken.None);

                    Log.Information("Courses seeding finished: {Report}", report);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding courses.");
                }
            }

            if (args.Contains("--seed-articles") || app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var rows = await ArticleSeeder.SeedAsync(dbContext, CancellationToken.None);
                    Log.Information("Articles seeding finished: {Rows} rows written.", rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding articles.");
                }
            }

            if (args.Contains("--seed-about-us") || app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var rows = await AboutUsSeeder.SeedAsync(dbContext, CancellationToken.None);
                    await LandingPageSeeder.SeedAsync(dbContext, CancellationToken.None);
                    Log.Information("AboutUs seeding finished: {Rows} rows written.", rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding AboutUs.");
                }
            }

            if (args.Contains("--seed-subscription-plans"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    await CourseCategorySeeder.SeedAsync(dbContext, CancellationToken.None);
                    var rows = await SubscriptionPlanSeeder.SeedAsync(dbContext, CancellationToken.None);

                    Log.Information("Subscription plans seeding finished: {Rows} rows written.", rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding subscription plans.");
                }
            }

            if (args.Contains("--seed-sessions"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var scheduling = scope.ServiceProvider.GetRequiredService<IOptions<SchedulingOptions>>().Value;
                    var rows = await SessionSeeder.SeedAsync(dbContext, scheduling, CancellationToken.None);

                    Log.Information("Session seeding finished: {Rows} sessions, bookings and reschedule asks written.", rows);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while seeding sessions.");
                }
            }

            if (args.Contains("--purge-deleted-users"))
            {
                using var scope = app.Services.CreateScope();
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                    var deletionService = scope.ServiceProvider.GetRequiredService<IUserAccountDeletionService>();

                    var softDeletedUserIds = await dbContext.ApplicationUsers.IgnoreQueryFilters()
                        .Where(u => u.IsDeleted)
                        .Select(u => u.Id)
                        .ToListAsync();

                    Log.Information("Found {Count} soft-deleted user(s) to purge.", softDeletedUserIds.Count);
                    foreach (var userId in softDeletedUserIds)
                    {
                        await deletionService.HardDeleteUserAsync(userId);
                        Log.Information("Successfully hard-deleted user {UserId}", userId);
                    }
                    Log.Information("Purge completed successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "An error occurred while purging soft-deleted users.");
                }
                return;
            }

            try
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                await CourseCategorySeeder.SeedAsync(dbContext, CancellationToken.None);
                await SubscriptionPlanSeeder.SeedAsync(dbContext, CancellationToken.None);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Could not run startup course categories and subscription plans seeding.");
            }

            app.RegisterSchedulingRecurringJobs();


            await app.RunAsync();
        }
    }

    public class HideNetTrackerControllersConvention : Microsoft.AspNetCore.Mvc.ApplicationModels.IControllerModelConvention
    {
        public void Apply(Microsoft.AspNetCore.Mvc.ApplicationModels.ControllerModel controller)
        {
            if ((controller.ControllerType.Assembly.FullName != null && controller.ControllerType.Assembly.FullName.Contains("NetTracker", StringComparison.OrdinalIgnoreCase)) ||
                (controller.ControllerType.Namespace != null && controller.ControllerType.Namespace.Contains("Tracker", StringComparison.OrdinalIgnoreCase)))
            {
                controller.ApiExplorer.IsVisible = false;
                foreach (var action in controller.Actions)
                {
                    action.ApiExplorer.IsVisible = false;
                }
            }
        }
    }
}
