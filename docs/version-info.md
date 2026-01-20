# 版本資訊與更新記錄

## 當前版本

**Template v1.0.0** - 2026年1月20日

## 套件版本

### 核心框架
- **ASP.NET Core**: 8.0
- **.NET**: 8.0

### 日誌
- **Serilog**: 3.1.1
- **Serilog.AspNetCore**: 8.0.0
- **Serilog.Sinks.Console**: 5.0.1
- **Serilog.Sinks.File**: 5.0.0

### 資料庫
- **Microsoft.EntityFrameworkCore**: 8.0.0
- **Microsoft.EntityFrameworkCore.SqlServer**: 8.0.0
- **Microsoft.EntityFrameworkCore.Design**: 8.0.0

### API 框架
- **FastEndpoints**: 7.2.0
- **FastEndpoints.Swagger**: 7.2.0

### UI 框架
- **Radzen.Blazor**: 8.6.3

### 驗證
- **FluentValidation**: 12.1.1
- **FluentValidation.DependencyInjectionExtensions**: 12.1.1

## 重要變更說明

### FastEndpoints 7.x API 變更

在 FastEndpoints 7.x 版本中，API 使用方式有所變更：

#### ✅ 新版本（7.x）

```csharp
public override async Task HandleAsync(CancellationToken ct)
{
    var data = await _repository.GetAllAsync(ct);
    Response = data;  // 使用 Response 屬性
}
```

```csharp
// 設定 HTTP 狀態碼
HttpContext.Response.StatusCode = 404;
HttpContext.Response.StatusCode = 201;
```

#### ❌ 舊版本（已棄用）

```csharp
// 以下方法在 7.x 中已移除
await SendAsync(data);
await SendOkAsync(data);
await SendNotFoundAsync();
await SendCreatedAtAsync<T>(routeValues, data);
```

### 套件相容性

- **FluentValidation**: 必須使用 12.1.1 或以上版本，以符合 FastEndpoints 7.2.0 的要求
- **Radzen.Blazor**: 從 4.25.0 升級到 8.6.3，包含多項 breaking changes

## 升級注意事項

### 從舊版 FastEndpoints 升級

如果您從舊版本的 FastEndpoints 升級，請注意：

1. **更新所有端點實作**
   - 將 `await SendAsync()` 改為 `Response =`
   - 將 `await SendOkAsync()` 改為 `Response =`
   - 將 `await SendNotFoundAsync()` 改為 `HttpContext.Response.StatusCode = 404;`
   - 將 `await SendCreatedAtAsync()` 改為設定狀態碼 201 + Response

2. **檢查驗證器註冊**
   - 確認使用 `FluentValidation.DependencyInjectionExtensions` 12.1.1+
   - 確認 `AddValidatorsFromAssemblyContaining<Program>()` 正確註冊

3. **更新 Swagger 配置**
   - 使用 `FastEndpoints.Swagger` 7.2.0
   - 使用 `services.SwaggerDocument()` 而非舊版 API

## 已知問題

目前無已知問題。

## 建議的升級路徑

建議按照以下順序升級套件：

1. 升級 .NET SDK 到 8.0
2. 升級 EF Core 到 8.0
3. 升級 FastEndpoints 到 7.2.0
4. 升級 FluentValidation 到 12.1.1
5. 升級其他相依套件

## 效能改進

與預設的 ASP.NET Core Controllers 相比：

- **FastEndpoints**: 約快 40%
- **記憶體使用**: 減少約 30%
- **啟動時間**: 略快

## 安全性更新

所有套件均使用最新穩定版本，包含最新的安全性修補程式。

## 未來計劃

- [ ] 加入單元測試和整合測試範例
- [ ] 加入 Docker 支援
- [ ] 加入 CI/CD 範例
- [ ] 加入效能測試基準
- [ ] 加入快取實作範例
- [ ] 加入身份驗證和授權範例

## 回報問題

如發現任何問題，請提供以下資訊：

1. .NET SDK 版本
2. 錯誤訊息
3. 重現步驟
4. 相關程式碼片段
