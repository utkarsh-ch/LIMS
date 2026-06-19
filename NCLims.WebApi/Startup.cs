using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NCLims.Data;
using NCLims.WebApi.Controllers;
using Serilog;

namespace NCLims.WebApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var connectionString = Configuration.GetConnectionString("DefaultConnection");
            Log.Logger = SerilogConfiguration.CreateConfiguration(connectionString).CreateLogger();
            AppDomain.CurrentDomain.DomainUnload += (o, e) => Log.CloseAndFlush();
            services.AddLogging(lb =>
            {
                lb.AddDebug();
                lb.AddSerilog();
            });

            Log.Information("Starting up. 1");

            services.AddDbContext<NCLimsContext>(options =>
                options.UseSqlServer(connectionString), ServiceLifetime.Transient);

            services.AddControllers();

            services.AddScoped<IUserResolverService, ApiUserResolverService>();
            services.AddScoped<NCLimsContextFactory>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
