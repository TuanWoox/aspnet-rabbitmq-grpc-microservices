using Microsoft.EntityFrameworkCore;
using PlatformService.AsyncDataServices;
using PlatformService.Data;
using PlatformService.SyncDataServices.Grpc;
using PlatformService.SyncDataServices.Http;
using Scalar.AspNetCore;

namespace PlatformService
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            _env = env;
        }

        public IConfiguration Configuration { get; }

        private IWebHostEnvironment _env;

        // Register services
        public void ConfigureServices(IServiceCollection services)
        {
            if (_env.IsProduction())
            {
                Console.WriteLine("--> Using MySQLDb");
                var connectionString = Configuration.GetConnectionString("PlatformsConn");
                var serverVersion = new MySqlServerVersion(new Version(8, 4, 6));
                if (!string.IsNullOrEmpty(connectionString))
                {
                    services.AddDbContext<AppDbContext>(opt =>
                    {
                        opt.UseMySql(connectionString, serverVersion);
                    });
                }
                else Console.WriteLine("You have not set the connection string yet");
            }
            else
            {
                Console.WriteLine("--> Use InMem Db");
                services.AddDbContext<AppDbContext>(opt =>
                {
                    opt.UseInMemoryDatabase("InMem");
                });
            }
            services.AddScoped<IPLatFormRepo, PlatformRepo>();
            services.AddSingleton<IMessageBusClient, MessageBusClient>();
            services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();
            services.AddControllers();
            services.AddGrpc();
            services.AddAutoMapper(cfg => cfg.ShouldMapMethod = _ => false,
            AppDomain.CurrentDomain.GetAssemblies());
            services.AddOpenApi();

        }

        // Configure middleware pipeline
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseRouting();

            app.UseAuthorization();

            app.UseHttpsRedirection();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                if (env.IsDevelopment())
                {
                    endpoints.MapOpenApi();
                    endpoints.MapScalarApiReference();
                }
                endpoints.MapGrpcService<GrpcPlatformService>();

                endpoints.MapGet("/protos/platforms.proto", async context =>
                {
                    await context.Response.WriteAsync(File.ReadAllText("Protos/platforms.proto"));
                });
            });

            PrepDb.PrepPopulation(app, env.IsProduction());

            Console.WriteLine($"--> CommandService Endpoint {Configuration["CommandService"]}");
        }
    }
}