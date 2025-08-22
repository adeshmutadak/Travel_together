
using CommonLayer;
using CommonLayer.EncryptAndDecrypt;
using CommonLayer.Logging;
using Microsoft.EntityFrameworkCore;
using Repository;
using Serilog;
using Services;
using Travel_Together.Data;

namespace Travel_Together
{
    public class Program
    {
        public static void Main(string[] args)
        {


            var builder = WebApplication.CreateBuilder(args);
            // Configure Serilog using appsettings.json
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .CreateLogger();

            // Replace default logging with Serilog
            builder.Host.UseSerilog();
            // Add services to the container.
            Log.Information("Logger test: Hello from Serilog!");

            builder.Services.AddDbContext<TravelTogetherDbContext>(options =>
            options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));

            //Addding Services started here
            builder.Services.AddSingleton<ILoggerManager, LoggerManager>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IAuthRepo, AuthRepo>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<ICryptoHelper, CryptoHelper>();

            //Addding Services End here
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
