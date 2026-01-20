# Template 專案使用指南

> **版本**: 1.0.0 | **框架**: .NET 8.0 | **最後更新**: 2026年1月20日  
> 📖 [版本資訊與更新記錄](docs/version-info.md)

## 📋 專案概述

這是一個企業級 ASP.NET Core 8 專案模板，整合了現代化開發技術棧和最佳實踐。

## 🏗️ 架構設計

### 分層架構（輕量 DDD）

```
Template/
├── Core/                      # 核心層（Domain Layer）
│   ├── Entities/             # 實體
│   ├── Interfaces/           # 介面定義
│   ├── DTOs/                 # 資料傳輸物件
│   └── Exceptions/           # 自定義異常
│
├── Infrastructure/           # 基礎設施層
│   ├── Data/                # EF Core DbContext
│   └── Repositories/        # Repository 實作
│
├── Endpoints/               # API 端點（FastEndpoints）
├── Validators/              # FluentValidation 驗證器
├── Extensions/              # 靜態擴充方法
├── Middleware/              # 自定義中介軟體
├── Pages/                   # Blazor 頁面
└── Shared/                  # Blazor 共用組件
```

## 🛠️ 技術棧

### 核心框架
- **ASP.NET Core 8.0**
- **C# 12**
- **Blazor Server**

### 資料存取
- **Entity Framework Core 8.0**
- **Repository Pattern**
- **SQL Server**

### API 框架
- **FastEndpoints** - 高效能 API 端點
- **Swagger/OpenAPI** - API 文檔

### 日誌
- **Serilog** - 結構化日誌
  - Console 輸出
  - File 輸出（每日滾動）

### UI 框架
- **Radzen.Blazor** - 企業級組件庫

### 驗證
- **FluentValidation** - 流暢的驗證邏輯

## 🚀 快速開始

### 1. 先決條件

- .NET 8 SDK
- SQL Server 或 LocalDB
- Visual Studio 2022 / VS Code / Rider

### 2. 設定資料庫

1. 修改 `appsettings.json` 中的連接字串：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "您的連接字串"
  }
}
```

2. 建立資料庫遷移：

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. 執行專案

```bash
dotnet run
```

或使用 Visual Studio 按 F5

### 4. 訪問應用程式

- **Blazor UI**: https://localhost:5001
- **Swagger API**: https://localhost:5001/swagger
- **API Endpoints**: https://localhost:5001/api/*

## 📝 使用範例

### 建立新的實體

1. 在 `Core/Entities/` 建立實體類別：

```csharp
public class YourEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    // 其他屬性...
}
```

2. 在 `Infrastructure/Data/AppDbContext.cs` 加入 DbSet：

```csharp
public DbSet<YourEntity> YourEntities => Set<YourEntity>();
```

3. 建立遷移：

```bash
dotnet ef migrations add AddYourEntity
dotnet ef database update
```

### 建立 API 端點

在 `Endpoints/` 建立新端點：

```csharp
public class GetYourEntitiesEndpoint : EndpointWithoutRequest<List<YourEntityDto>>
{
    private readonly IRepository<YourEntity> _repository;

    public GetYourEntitiesEndpoint(IRepository<YourEntity> repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/your-entities");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var entities = await _repository.GetAllAsync(ct);
        Response = entities;
    }
}
```

### 建立驗證器

在 `Validators/` 建立驗證器：

```csharp
public class YourRequestValidator : AbstractValidator<YourRequest>
{
    public YourRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("名稱不能為空")
            .MaximumLength(200).WithMessage("名稱不能超過200個字元");
    }
}
```

## 🔧 進階配置

### Options Pattern 配置

1. 建立配置類別：

```csharp
public class YourSettings
{
    public const string SectionName = "YourSettings";
    public string Option1 { get; set; } = string.Empty;
}
```

2. 在 `appsettings.json` 加入配置：

```json
{
  "YourSettings": {
    "Option1": "value"
  }
}
```

3. 在 `Extensions/ServiceCollectionExtensions.cs` 註冊：

```csharp
services.Configure<YourSettings>(
    configuration.GetSection(YourSettings.SectionName));
```

### 自定義服務註冊

在 `Extensions/ServiceCollectionExtensions.cs` 的 `AddApplicationServices` 方法中：

```csharp
public static IServiceCollection AddApplicationServices(
    this IServiceCollection services)
{
    services.AddScoped<IYourService, YourService>();
    return services;
}
```

### 自定義中介軟體

1. 在 `Middleware/` 建立中介軟體
2. 在 `Extensions/ApplicationBuilderExtensions.cs` 註冊

## 📊 日誌記錄

使用 Serilog 進行結構化日誌記錄：

```csharp
_logger.LogInformation("處理 {EntityName}，ID: {Id}", entityName, id);
_logger.LogWarning("警告訊息: {Message}", message);
_logger.LogError(ex, "錯誤訊息: {Message}", ex.Message);
```

日誌檔案位置：`logs/log-yyyyMMdd.txt`

## 🧪 測試

（待實作）

- 單元測試：使用 xUnit
- 整合測試：使用 WebApplicationFactory
- Mock：使用 Moq

## 📦 部署

### 發布應用程式

```bash
dotnet publish -c Release -o ./publish
```

### Docker 部署

（待實作 Dockerfile）

## 🤝 貢獻指南

1. 遵循現有的程式碼風格
2. 使用有意義的提交訊息
3. 所有公開 API 都要加上 XML 註解
4. 保持程式碼簡潔和可測試性

## 📄 授權

MIT License

## � 延伸閱讀

### 內部文檔
- [架構說明](docs/architecture.md) - DDD 分層架構詳解
- [技術棧文檔](docs/tech-stack.md) - 所有技術的詳細配置和最佳實踐
- [FastEndpoints 使用指南](docs/fastendpoints-guide.md) - FastEndpoints 7.x 完整使用說明
- [專案檢查清單](docs/project-checklist.md) - 新專案啟動檢查清單

### 外部資源
- [ASP.NET Core 文檔](https://docs.microsoft.com/aspnet/core)
- [FastEndpoints 文檔](https://fast-endpoints.com/)
- [Serilog 文檔](https://serilog.net/)
- [EF Core 文檔](https://docs.microsoft.com/ef/core)
- [Radzen Blazor 文檔](https://blazor.radzen.com/)
- [FluentValidation 文檔](https://docs.fluentvalidation.net/)
