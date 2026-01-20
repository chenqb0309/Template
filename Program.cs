using Serilog;
using Template.Extensions;

var builder = WebApplication.CreateBuilder(args);

try
{
    // 配置 Serilog
    builder.AddSerilogConfiguration();

    // 註冊服務
    builder.Services
        .AddConfigurationOptions(builder.Configuration)
        .AddDatabaseServices(builder.Configuration)
        .AddApplicationServices()
        .AddValidationServices()
        .AddFastEndpointServices()
        .AddSwaggerDocumentation()
        .AddBlazorServices();

    var app = builder.Build();

    // 配置中介軟體管道
    app.ConfigurePipeline();

    Log.Information("應用程式啟動成功 - Environment: {Environment}", app.Environment.EnvironmentName);
    
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "應用程式啟動失敗");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
