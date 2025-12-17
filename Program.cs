using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Services;
using EquityToolsBackground.Jobs;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Models;
using EquityToolsBackground.API;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging
Log.SetLog4NetConfiguration();
Log.Info("EquityToolsBackground Worker starting...");

// Configure AppSettings
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("EmailConfiguration"));

// Configure Database
builder.Services.AddDbContext<EquityToolsDBContext>(x => 
    x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Core Services
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<JobsService>();
builder.Services.AddScoped<IBrokerIntegrationAPI, BrokerIntegrationAPI>();
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<IFTPAPI, FTPAPI>();
builder.Services.AddScoped<IAFB120CustomerService, AFB120CustomerService>();
builder.Services.AddScoped<IAFB120StatementService, AFB120StatementService>();
builder.Services.AddScoped<IAFB120BatchService, AFB120BatchService>();
builder.Services.AddScoped<IEFTFileService, EFTFileService>();
builder.Services.AddScoped<IEFTHeaderService, EFTHeaderService>();
builder.Services.AddScoped<IEFTTransactionService, EFTTransactionService>();
builder.Services.AddScoped<INotificationDetailService, NotificationDetailService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INotificationTempateService, NotificationTempateService>();
builder.Services.AddScoped<INotificationTemplateContactService, NotificationTemplateContactService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IProcessNotification, ProcessNotification>();
builder.Services.AddScoped<IATSServerService, ATSServerService>();
builder.Services.AddScoped<IVodacomBTWService, VodacomBTWService>();
builder.Services.AddScoped<IVodacomBTWBatchService, VodacomBTWBatchService>();
builder.Services.AddScoped<IVodacomBTWBatchService, VodacomBTWBatchService>();
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();


// Register Background Jobs
builder.Services.AddSingleton<AFB120Job>();
builder.Services.AddSingleton<VodacomBTWJob>();
builder.Services.AddSingleton<ATMBalanceJob>();
// builder.Services.AddSingleton<ATSCheckJob>();
builder.Services.AddSingleton<ServicesJob>();

// Register Jobs as Hosted Services
builder.Services.AddHostedService(provider => provider.GetRequiredService<AFB120Job>());
builder.Services.AddHostedService(provider => provider.GetRequiredService<VodacomBTWJob>());
builder.Services.AddHostedService(provider => provider.GetRequiredService<ATMBalanceJob>());
// builder.Services.AddHostedService(provider => provider.GetRequiredService<ATSCheckJob>());
builder.Services.AddHostedService(provider => provider.GetRequiredService<ServicesJob>());

var host = builder.Build();

Log.Info("EquityToolsBackground Worker started successfully");

host.Run();
