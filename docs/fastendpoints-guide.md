# FastEndpoints 7.x 使用指南

## 版本資訊

本專案使用 **FastEndpoints 7.2.0**，以下是實際的 API 使用方式。

## 基本端點實作

### 無請求參數的端點

```csharp
public class GetProductsEndpoint : EndpointWithoutRequest<List<ProductDto>>
{
    private readonly IRepository<Product> _repository;

    public GetProductsEndpoint(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "取得所有產品";
            s.Description = "取得產品清單";
            s.Responses[200] = "成功";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var products = await _repository.GetAllAsync(ct);
        
        // 使用 Response 屬性設定回應資料
        Response = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            // ... 其他屬性
        }).ToList();
    }
}
```

### 有請求參數的端點

```csharp
public class GetProductByIdEndpoint : Endpoint<GetProductByIdRequest, ProductDto>
{
    private readonly IRepository<Product> _repository;

    public GetProductByIdEndpoint(IRepository<Product> repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/products/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "根據ID取得產品";
            s.Responses[200] = "成功";
            s.Responses[404] = "找不到產品";
        });
    }

    public override async Task HandleAsync(GetProductByIdRequest req, CancellationToken ct)
    {
        var product = await _repository.GetByIdAsync(req.Id, ct);

        if (product == null)
        {
            // 使用 HttpContext 設定狀態碼
            HttpContext.Response.StatusCode = 404;
            return;
        }

        Response = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            // ... 其他屬性
        };
    }
}

public class GetProductByIdRequest
{
    public int Id { get; set; }
}
```

### 建立資源的端點 (POST)

```csharp
public class CreateProductEndpoint : Endpoint<CreateProductRequest, ProductDto>
{
    private readonly IRepository<Product> _repository;
    private readonly IValidator<CreateProductRequest> _validator;

    public CreateProductEndpoint(
        IRepository<Product> repository,
        IValidator<CreateProductRequest> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public override void Configure()
    {
        Post("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "建立新產品";
            s.Responses[201] = "建立成功";
            s.Responses[400] = "驗證失敗";
        });
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var product = new Product
        {
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            StockQuantity = req.StockQuantity,
            Category = req.Category,
            IsActive = true
        };

        var created = await _repository.AddAsync(product, ct);

        // 設定 201 Created 狀態碼
        HttpContext.Response.StatusCode = 201;
        
        Response = new ProductDto
        {
            Id = created.Id,
            Name = created.Name,
            // ... 其他屬性
        };
    }
}
```

## HTTP 狀態碼設定

### 常見狀態碼

```csharp
// 200 OK - 預設，或使用 Response 屬性
Response = data;

// 201 Created
HttpContext.Response.StatusCode = 201;
Response = createdData;

// 204 No Content
HttpContext.Response.StatusCode = 204;

// 400 Bad Request
HttpContext.Response.StatusCode = 400;

// 404 Not Found
HttpContext.Response.StatusCode = 404;

// 500 Internal Server Error
HttpContext.Response.StatusCode = 500;
```

## 驗證整合

### 使用 FluentValidation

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

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("庫存數量不能為負數");
    }
}
```

FastEndpoints 會自動執行驗證，驗證失敗時返回 400 Bad Request。

## Swagger 配置

### 端點文檔

```csharp
public override void Configure()
{
    Get("/api/products");
    AllowAnonymous();
    
    Summary(s =>
    {
        s.Summary = "取得所有產品";
        s.Description = "取得產品清單，包含所有啟用的產品";
        s.ExampleRequest = new GetProductsRequest { /* ... */ };
        s.ResponseExamples[200] = new List<ProductDto> { /* ... */ };
        s.Responses[200] = "成功返回產品列表";
        s.Responses[500] = "伺服器錯誤";
    });
}
```

## 依賴注入

### 註冊服務

在 `Extensions/ServiceCollectionExtensions.cs`：

```csharp
public static IServiceCollection AddApiServices(this IServiceCollection services)
{
    // FastEndpoints 會自動掃描並註冊所有端點
    services.AddFastEndpoints();
    
    return services;
}
```

### 在端點中使用服務

```csharp
public class MyEndpoint : Endpoint<MyRequest, MyResponse>
{
    private readonly IMyService _myService;
    private readonly ILogger<MyEndpoint> _logger;

    // 建構函式注入
    public MyEndpoint(IMyService myService, ILogger<MyEndpoint> logger)
    {
        _myService = myService;
        _logger = logger;
    }

    public override async Task HandleAsync(MyRequest req, CancellationToken ct)
    {
        _logger.LogInformation("處理請求: {@Request}", req);
        var result = await _myService.ProcessAsync(req, ct);
        Response = result;
    }
}
```

## 最佳實踐

### 1. 使用 Response 屬性

✅ **推薦**：
```csharp
Response = data;
```

❌ **避免**（7.x 版本中不存在）：
```csharp
await SendAsync(data);  // 此方法在 7.x 中已移除
```

### 2. 明確設定狀態碼

```csharp
// 建立資源
HttpContext.Response.StatusCode = 201;
Response = createdData;

// 找不到資源
HttpContext.Response.StatusCode = 404;
return;
```

### 3. 使用描述性的端點名稱

```csharp
// Good
public class GetProductByIdEndpoint
public class CreateProductEndpoint
public class UpdateProductEndpoint
public class DeleteProductEndpoint

// Bad
public class ProductEndpoint1
public class ProductHandler
```

### 4. 善用 Summary 增強 API 文檔

```csharp
Summary(s =>
{
    s.Summary = "簡短描述";
    s.Description = "詳細描述功能";
    s.Responses[200] = "成功的情況";
    s.Responses[400] = "失敗的情況";
});
```

## 效能提示

1. **避免過度查詢**：使用 `AsNoTracking()` 進行唯讀操作
2. **使用分頁**：大量資料時使用分頁避免記憶體問題
3. **快取**：頻繁存取的資料使用快取
4. **非同步**：所有 I/O 操作都使用 async/await

## 參考資源

- [FastEndpoints 官方文檔](https://fast-endpoints.com/)
- [GitHub Repository](https://github.com/FastEndpoints/FastEndpoints)
- [範例專案](https://github.com/FastEndpoints/FastEndpoints/tree/main/Src/Templates)
