using Blazored.Modal;
using Blazored.Toast;
using CurrieTechnologies.Razor.Clipboard;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NCLims.App.Areas.Identity;
using NCLims.App.Infrastructure.Utilities;
using NCLims.Business;
using NCLims.Business.FileStorage;
using NCLims.Business.Identity;
using NCLims.ConfidentCannabisApi;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.MetrcApi;
using NCLims.Models;
using NCLims.Utilities.HmacAuthentication;
using Serilog;
using System;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.OpenApi.Models;
using NCLims.ClientApiBusiness.Services;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using Microsoft.Extensions.FileProviders;
using System.IO;
using System.Text;
using Lims6000.ClientUIApiBusiness;
using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Receiving;
using Lims6000.ClientUIApiBusiness.CustomerPortal.Services;
using Swashbuckle.AspNetCore.Filters;
using static NCLims.App.ClientControllers.FilterExamples;
using NCLims.App.Pages;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using NCLims.App.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NCLims.Business.Lims6000;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Business.Lims6000.Parsers;
using NCLims.Business.Lims6000.ReagentPrepLog;
using NCLims.Business.Lims6000.Results;
using Lims6000.ClientUIApiBusiness.Helper;


namespace NCLims.App;

public class Startup
{
    private readonly IWebHostEnvironment _env;

    public Startup(IConfiguration configuration, IWebHostEnvironment env)
    {
        _env = env;
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
    public void ConfigureServices(IServiceCollection services)
    {
        var connectionString = Configuration.GetConnectionString("NCLimsConnection");
        Log.Logger = SerilogConfiguration.CreateConfiguration(connectionString).CreateLogger();
        AppDomain.CurrentDomain.DomainUnload += (o, e) => Log.CloseAndFlush();
        services.AddLogging(lb =>
        {
            lb.AddDebug();
            lb.AddSerilog();
        });

        //      services.AddControllers();

        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ConfigureForPolymorphism();
                // Include null values in JSON responses to ensure consistency between new and existing items
                options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never;
                // Use camelCase property naming
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });


        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.EnableAnnotations();

            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "NCLims API",
                Description = "API documentation for NCLims"
            });

            c.DocumentFilter<IncludeSpecificControllersDocumentFilter>();

            c.AddSecurityDefinition("basic", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "basic",
                In = ParameterLocation.Header,
                Description = "Enter your API ID as the username and your API Key as the password."
            });

            // Add Basic Authentication requirement
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "basic"
                }
            },
            Array.Empty<string>()
        }
    });

            c.ExampleFilters();

        });

        services.AddSwaggerExamplesFromAssemblyOf<AnalytesBulkExportRequestExample>();

        Log.Information("Starting up. 1");

        services.AddDbContext<NCLimsContext>(options =>
            options.UseSqlServer(connectionString), ServiceLifetime.Transient);

        services.AddDefaultIdentity<ApplicationUser>(options => {
                options.SignIn.RequireConfirmedAccount = true;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<NCLimsContext>()
            .AddDefaultTokenProviders();

        // Configure cookie authentication paths for embedded scenarios
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Identity/Account/Login";
            options.LogoutPath = "/Identity/Account/Logout";
            options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            // Preserve return URL through authentication flows
            options.ReturnUrlParameter = "returnUrl";
            
            // Configure cookies for iframe sharing within same origin
            if (_env.IsDevelopment())
            {
                // For development, use Lax to work with HTTP
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            }
            else
            {
                // For production with HTTPS
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            }
            options.Cookie.IsEssential = true;
            options.Cookie.HttpOnly = true;
            options.Cookie.Name = ".AspNetCore.Identity.Application";
        });

        if (!_env.IsDevelopment())
        {
            var azureSignalrConnectionString = Configuration["Azure:SignalR:ConnectionString"];
            services.AddSignalR().AddAzureSignalR(options =>
            {
                options.ConnectionString = azureSignalrConnectionString;
                options.ServerStickyMode = Microsoft.Azure.SignalR.ServerStickyMode.Required;
            });
        }

        services.AddRazorPages();
        services.AddServerSideBlazor()
            .AddCircuitOptions(options =>
        {
            options.DetailedErrors = true;
        });

        services
            .AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<ApplicationUser>>();
        services.AddTelerikBlazor();
        services.AddFluentUIComponents();
        services.AddBlazoredModal();
        services.AddBlazoredToast();
        services.AddClipboard();
        services.AddHttpContextAccessor();
        services.AddScoped<IUserDetailsJwtService, UserDetailsJwtService>();

        Log.Information("Starting up. 2");

        // As per https://stackoverflow.com/questions/36401026/how-to-get-user-information-in-dbcontext-using-net-core
        services.AddScoped<IUserResolverService, UserResolverService>();
        services.AddScoped<ICcApiService, CcApiService>();
        services.AddScoped<ICcApiServiceV2, CcApiServiceV2>();
        services.AddScoped<ICcSampleCsvParser, CcSampleCsvParser>();
        services.AddScoped<ILabCounterService, LabCounterService>();
        services.AddScoped<LabCounterService>();
        services.AddScoped<NCLimsContextFactory>();
 //       services.AddScoped<ManifestService>();
 //       services.AddScoped<ReceivingService>();
        services.AddScoped<SelectorService>();
        services.AddScoped<ISelectorService, SelectorService>();
        services.AddScoped<ILabAssetsService, LabAssetsService>();
         services.AddScoped<IUserDetailService, UserDetailService>();
        services.AddScoped<INCLimsContextFactory, NCLimsContextFactory>(); //TODO: Investigate why?
     //   services.AddScoped<IExportService, ExportService>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<Lims6000.ClientUIApiBusiness.Admin.Responses.Auth.IUserAuthorizationService, Lims6000.ClientUIApiBusiness.Admin.Responses.Auth.UserAuthorizationService>();
        services.AddScoped<IEmailSender, EmailService>();
        services.AddScoped<IUserDoCService, UserDoCService>();

        services.AddSingleton<IReportQueueIndicatorService, ReportQueueIndicatorService>();
        services.AddSingleton<JsonSerializerOptions>(new JsonSerializerOptions()
        {
            AllowTrailingCommas = true,
        });
        //services.AddScoped<IMetrcApiService, MetrcApiService>();
        //services.AddScoped<IMetrcApiServiceV2, MetrcApiServiceV2>();
        services.AddScoped<IMetrcApiServiceJwt, MetrcApiServiceJwt>();
      //  services.AddScoped<IManifestReportService, ManifestReportService>();
        services.AddScoped<ILabTimeService, LabTimeService>();
     //   services.AddScoped<SudokuFileParser>();
        services.AddScoped<IPrepBatchService, PrepBatchService>();
     //   services.AddScoped<IPrepBatchBenchSheetService, PrepBatchBenchSheetService>();
        services.AddScoped<IPassFailCompleteService, PassFailCompleteService>();
        services.AddScoped<IAnalyticalBatchUtilities, AnalyticalBatchUtilities>();
        services.AddScoped<IAggregateRollupMethod, AggregateRollupMethod>();
        services.AddScoped<ISodokuService, SodokuService>();
        services.AddScoped<IManifestSampleAnalysisMethod, ManifestSampleAnalysisMethod>();
        services.AddScoped<IAnalyticalBatchService, AnalyticalBatchService>();
     //   services.AddScoped<IAnalyticalBatchBenchSheetService, AnalyticalBatchBenchSheetService>();
        services.AddScoped<IMoistureContentService, MoistureContentService>();
        services.AddScoped<IQCValidationService, QCValidationService>();
        services.AddScoped<INBAnalysisService, NBAnalysisService>();
        services.AddScoped<INavMenuService, NavMenuService>();
        services.AddScoped<ILayoutService, LayoutService>();
        services.AddScoped<IResultService, ResultService>();
        services.AddScoped<ILabDocumentService, LabDocumentService>();
        services.AddScoped<INBAnalysisService, NBAnalysisService>();
        services.AddScoped<IDataFileParsingService, DataFileParsingService>();
   //     services.AddScoped<IInstrumentFileImportService, InstrumentFileImportService > ();
        services.AddScoped<ReagentPrepLogService>();
        //services.AddScoped<IBatchWorkFlowService, BatchWorkFlowService>();

        services.AddScoped<IClientAuthenticationService, ClientAuthenticationService>();
        services.AddScoped<INCUserService, NCUserService>();
        services.AddScoped<INCSampleService, NCSampleService>();
        services.AddScoped<INCOrderService, NCOrderService>();
        services.AddScoped<INCClientService, NCClientService>();
        //services.AddScoped<ITestsService, TestsService>();
        //services.AddScoped<IPotencyTargetAnalyzerService, PotencyTargetAnalyzerService>();
        // Yes, we need both.  This one is for Newbatch.
//        services.AddScoped<IPotencyTargetAnalysisService, PotencyTargetAnalysisService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<IMetrcReceivingService, MetrcReceivingService>();
        services.AddScoped<IMetrcReportingService, MetrcReportingService>();
        services.AddScoped<Lims6000.ClientUIApiBusiness.Analysis.IAnalysisService, Lims6000.ClientUIApiBusiness.Analysis.AnalysisService>();
        services.AddScoped<IManifestReceivingService, ManifestReceivingService>();
        // Use factory to create ManifestImportService without IUserDetailService dependency
        // (which requires Blazor's AuthenticationStateProvider and doesn't work in API context)
        services.AddScoped<ManifestImportService>(sp =>
            new ManifestImportService(
                sp.GetRequiredService<ILabCounterService>(),
                sp.GetRequiredService<NCLimsContextFactory>(),
                sp.GetRequiredService<ISelectorService>()));

        Log.Information("Starting up. 3");

        services.AddScoped<HttpClient>();
    //    services.AddHttpClient<ICcApiService, CcApiService>();

        // As per https://docs.microsoft.com/en-us/aspnet/core/security/authentication/accconfirm?view=aspnetcore-3.1&tabs=visual-studio
        services.AddTransient<IEmailSender, EmailService>();

        ConfigureFileStorage(services);
 //       services.AddScoped<IPrepBatchService, PrepBatchService>();

        // As per https://github.com/softawaregmbh/library-authentication
        var hmacAuthenticatedApps = this.Configuration
            .GetSection("Authentication")
            .GetSection("HmacAuthenticatedApps")
            .Get<HmacAuthenticationClientConfiguration[]>()
            .ToDictionary(e => e.AppId, e => e.ApiKey);
        services.AddTransient<IHmacAuthorizationProvider>(_ =>
            new MemoryHmacAuthenticationProvider(hmacAuthenticatedApps));
        services
            .AddAuthentication()
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = Configuration["Jwt:Issuer"],
                    ValidAudience = Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
                };
            })
            .AddJwtBearer("ClientJwtBearer", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = Configuration["ClientJwt:Issuer"],
                    ValidAudience = Configuration["ClientJwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(Configuration["ClientJwt:Key"]))
                };
            })
            .AddHmacAuthentication(HmacAuthenticationDefaults.AuthenticationScheme, "HMAC Authentication", o =>
            {
                o.MaxRequestAgeInSeconds = HmacAuthenticationDefaults.MaxRequestAgeInSeconds;
                o.HmacAuthenticatedApps = hmacAuthenticatedApps;
            });

        services.AddValidatorsFromAssembly(Assembly.Load("NCLims.Business"));
        services.AddValidatorsFromAssembly(Assembly.Load("NCLims.Models"));
    }

    private void ConfigureFileStorage(IServiceCollection services)
    {
        var azureFileStorageFolder = new AzureFileStorageFolder()
        {
            ClientLogoFolder = "Client Logos",
            SampleFolder = "Sample Images",
            SampleReportFolder = "Sample Reports",
            RawDataFileFolder = "Raw Data Files",
            ManifestReportFolder = "Manifest Reports",
            LabDocumentsFolder = "Lab Documents"
        };

        if (_env.IsDevelopment())
        {
            var localFileStorageConfiguration = this.Configuration
                .GetSection("FileStorage")
                .GetSection("Configuration")
                .Get<FileStorageConfiguration>();
            services.AddScoped(provider => localFileStorageConfiguration);
            services.AddScoped(provider => azureFileStorageFolder);
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
        }
        else
        {
            var azureFileStorageConfiguration = new FileStorageConfiguration()
            {
                Azure = new AzureConfiguration
                {
                    ConnectionString = Environment.GetEnvironmentVariable("FileShareConnectionString"),
                    ShareName = Environment.GetEnvironmentVariable("FileShareName")
                }
            };
            services.AddScoped(provider => azureFileStorageConfiguration);
            services.AddScoped(provider => azureFileStorageFolder);
            services.AddScoped<IFileStorageService, AzureFileStorageService>();
        }
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        Console.WriteLine("=== NCLims.App Starting - Console logging is working ===");
        
        app.UseCors("AllowAll");

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseDatabaseErrorPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        // Serve React app static files from /client/ path
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "client")),
            RequestPath = "/client"
        });

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "swagger-ui")),
            RequestPath = "/swagger-ui"
        });

        app.UseSwagger();

        // Enable middleware to serve Swagger UI (HTML, JS, CSS, etc.)
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "NCLims API V1");
            c.RoutePrefix = "swagger-ui"; // Custom route
        });
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapBlazorHub();
            
            // Primary entry point - redirect root to React app
            endpoints.MapGet("", context => 
            {
                context.Response.Redirect("/client/", true);
                return Task.CompletedTask;
            });
            
            // Serve React app at /client/ and /client/*
            endpoints.MapFallbackToFile("client", "client/index.html");
            endpoints.MapFallbackToFile("client/{**slug}", "client/index.html");
            
            // Blazor fallback for all other routes (will use App.razor layout detection)
            endpoints.MapFallbackToPage("/_Host");
        });
    }
}
