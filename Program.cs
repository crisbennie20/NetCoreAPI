
using Serilog.Events;
using Serilog;
using NetCoreAPI.Services;
using Microsoft.EntityFrameworkCore;
using NetCoreAPI.Models;
using Microsoft.AspNetCore.Authentication;

//namespace NetCoreAPI
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.
//            builder.Configuration.AddJsonFile("appsettings.json", optional: false);

//            builder.Logging.ClearProviders().AddSerilog(new LoggerConfiguration()
//                    .MinimumLevel.Debug()
//                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
//                    .Enrich.FromLogContext()
//                    .WriteTo.File(@"C:\Cris_log\NetCore.txt")
//                    .CreateLogger());

//            builder.Services.AddControllers();
//            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();

//            builder.Services.AddDbContext<DataContext>((serviceProvider, options) =>
//            {
//                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
//                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
//            });

//            builder.Services.AddScoped<FreshDeskTicket>();


//            builder.Services.AddCors(options =>
//            {
//                options.AddDefaultPolicy(builder =>
//                {
//                    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
//                });
//            });

//            var app = builder.Build();

//            // Configure the HTTP request pipeline.
//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI();
//            }

//            app.UseHttpsRedirection();

//            app.UseAuthorization();
//            app.UseCors();

//            app.MapControllers();

//            app.Run();
//        }
//    }
//}
var builder = WebApplication.CreateBuilder(args);
System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {

        builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});


var logFilePath = builder.Configuration.GetValue<string>("LogFile");

builder.Logging.ClearProviders().AddSerilog(new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .Enrich.FromLogContext()
                    .WriteTo.File(logFilePath)
                    .CreateLogger());

builder.Services.AddScoped<FreshDeskTicketService>();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();