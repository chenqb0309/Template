using Microsoft.EntityFrameworkCore;
using FastEndpoints;
using FastEndpoints.Swagger;
using FluentValidation;
using Radzen;
using Template.Core.Interfaces;
using Template.Infrastructure.Data;
using Template.Infrastructure.Repositories;

namespace Template.Extensions;

/// <summary>
/// 服務註冊擴充方法
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 註冊資料庫服務
    /// </summary>
    public static IServiceCollection AddDatabaseServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            });

            // Development 環境啟用敏感資料記錄
            if (configuration.GetValue<bool>("EnableSensitiveDataLogging"))
            {
                options.EnableSensitiveDataLogging();
            }
        });

        // 註冊 Repository
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }

    /// <summary>
    /// 註冊應用程式服務
    /// </summary>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // 在這裡註冊應用服務
        // services.AddScoped<IProductService, ProductService>();

        return services;
    }

    /// <summary>
    /// 註冊 FastEndpoints
    /// </summary>
    public static IServiceCollection AddFastEndpointServices(
        this IServiceCollection services)
    {
        services.AddFastEndpoints();

        return services;
    }

    /// <summary>
    /// 註冊 Swagger 文檔
    /// </summary>
    public static IServiceCollection AddSwaggerDocumentation(
        this IServiceCollection services)
    {
        services.SwaggerDocument(options =>
        {
            options.DocumentSettings = s =>
            {
                s.Title = "Template API";
                s.Version = "v1";
                s.Description = "企業級範本專案 API";
            };
        });

        return services;
    }

    /// <summary>
    /// 註冊 Blazor 服務
    /// </summary>
    public static IServiceCollection AddBlazorServices(
        this IServiceCollection services)
    {
        services.AddRazorPages();
        services.AddServerSideBlazor();
        
        // Radzen 服務
        services.AddRadzenComponents();

        return services;
    }

    /// <summary>
    /// 註冊驗證服務
    /// </summary>
    public static IServiceCollection AddValidationServices(
        this IServiceCollection services)
    {
        // FluentValidation 會自動掃描並註冊驗證器
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }

    /// <summary>
    /// 註冊設定選項
    /// </summary>
    public static IServiceCollection AddConfigurationOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 在這裡註冊 Options Pattern 配置
        // services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));

        return services;
    }
}
