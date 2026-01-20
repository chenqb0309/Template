# 技術棧文檔

## 核心技術

### ASP.NET Core 8.0

**用途**：Web 應用程式框架

**配置**：
```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);
```

**資源**：
- [官方文檔](https://docs.microsoft.com/aspnet/core)

---

### Entity Framework Core 8.0

**用途**：ORM（物件關聯對應）

**配置**：
```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    }));
```

**常用命令**：
```bash
# 建立遷移
dotnet ef migrations add MigrationName

# 更新資料庫
dotnet ef database update

# 移除最後一個遷移
dotnet ef migrations remove
```

**最佳實踐**：
- ✅ 使用 Repository Pattern
- ✅ 啟用自動重試
- ✅ 配置索引提升查詢效能
- ✅ 使用軟刪除

**資源**：
- [EF Core 文檔](https://docs.microsoft.com/ef/core)

---

### FastEndpoints 7.2.0

**用途**：高效能 API 端點框架

**版本**：7.2.0

**範例**：
```csharp
public class GetProductsEndpoint : EndpointWithoutRequest<List<ProductDto>>
{
    public override void Configure()
    {
        Get("/api/products");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var products = await _repository.GetAllAsync(ct);
        Response = products;
    }
}
```

**優點**：
- ✅ 比 Controller 快 40%
- ✅ 更好的可測試性
- ✅ 自動驗證整合

**資源**：
- [FastEndpoints 文檔](https://fast-endpoints.com/)

---

### Serilog

**用途**：結構化日誌記錄

**配置**：
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning"
      }
    }
  }
}
```

**使用範例**：
```csharp
_logger.LogInformation("處理產品 {ProductName}，ID: {ProductId}", name, id);
_logger.LogError(ex, "更新產品失敗: {Message}", ex.Message);
```

**輸出目標**：
- Console（開發環境）
- File（logs/log-yyyyMMdd.txt）

**資源**：
- [Serilog 文檔](https://serilog.net/)

---

### Radzen.Blazor 8.6.3

**用途**：Blazor UI 組件庫

**版本**：8.6.3

**安裝**：
```xml
<PackageReference Include="Radzen.Blazor" Version="8.6.3" />
```

**註冊服務**：
```csharp
services.AddRadzenComponents();
```

**常用組件**：
- RadzenDataGrid
- RadzenDialog
- RadzenButton
- RadzenTextBox

**資源**：
- [Radzen Blazor 文檔](https://blazor.radzen.com/)

---

### FluentValidation 12.1.1

**用途**：流暢的驗證邏輯

**版本**：12.1.1

**範例**：
```csharp
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("產品名稱不能為空")
            .MaximumLength(200).WithMessage("產品名稱不能超過200個字元");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("產品價格必須大於0");
    }
}
```

**註冊**：
```csharp
services.AddValidatorsFromAssemblyContaining<Program>();
```

**資源**：
- [FluentValidation 文檔](https://docs.fluentvalidation.net/)

---

## 開發工具

### VS Code 擴充功能

- C# Dev Kit
- C#
- NuGet Gallery
- REST Client
- GitLens

### CLI 工具

```bash
# 安裝 EF Core 工具
dotnet tool install --global dotnet-ef

# 更新工具
dotnet tool update --global dotnet-ef
```

---

## 效能優化建議

### 資料庫

- ✅ 使用 AsNoTracking() 進行唯讀查詢
- ✅ 建立適當的索引
- ✅ 避免 N+1 查詢問題
- ✅ 使用分頁查詢

### API

- ✅ 啟用回應快取
- ✅ 使用 gzip 壓縮
- ✅ 實作限流（Rate Limiting）

### 日誌

- ✅ 生產環境降低日誌等級
- ✅ 使用結構化日誌
- ✅ 定期清理舊日誌

---

## AI Prompt 快速生成

```
請為我的 ASP.NET Core 8 專案新增以下功能：

使用技術棧：
- FastEndpoints
- EF Core + Repository Pattern
- Serilog
- FluentValidation

需要：
1. 實體定義（繼承 BaseEntity）
2. DTO 和驗證器
3. CRUD API 端點
4. DbContext 配置

實體名稱：[您的實體名稱]
欄位：[欄位列表]
```
