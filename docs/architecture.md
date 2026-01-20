# 專案架構說明

## 分層架構

本專案採用輕量級 DDD（Domain-Driven Design）分層架構。

### Core（核心層）

**職責**：包含業務邏輯和領域模型

```
Core/
├── Entities/      # 領域實體
├── Interfaces/    # 介面定義
├── DTOs/         # 資料傳輸物件
└── Exceptions/   # 自定義異常
```

**原則**：
- ✅ 不依賴任何外部層
- ✅ 包含業務規則
- ✅ 定義介面契約

### Infrastructure（基礎設施層）

**職責**：實作資料存取和外部服務

```
Infrastructure/
├── Data/         # DbContext
└── Repositories/ # Repository 實作
```

**原則**：
- ✅ 實作 Core 層定義的介面
- ✅ 處理資料庫操作
- ✅ 處理外部 API 呼叫

### Presentation（展示層）

**職責**：API 端點和 UI

```
Endpoints/   # FastEndpoints API
Pages/       # Blazor 頁面
Shared/      # Blazor 共用組件
```

**原則**：
- ✅ 處理 HTTP 請求/回應
- ✅ UI 渲染
- ✅ 不包含業務邏輯

### Cross-Cutting（橫切關注點）

**職責**：通用功能

```
Extensions/   # 擴充方法
Middleware/   # 中介軟體
Validators/   # 驗證器
```

## 依賴方向

```
Presentation → Infrastructure → Core
     ↓              ↓
  Extensions    Middleware
```

**原則**：
- ✅ 外層依賴內層
- ✅ Core 層完全獨立
- ❌ 內層不可依賴外層

## 設計模式

### Repository Pattern

- 抽象資料存取層
- 提供統一的資料操作介面
- 便於單元測試

### Options Pattern

- 強型別配置管理
- 配置與程式碼分離
- 支援熱重載

### Dependency Injection

- 所有服務使用 DI
- 便於測試和維護
- 降低耦合度

## 最佳實踐

### 1. 關注點分離

- 每個類別只負責一件事
- 業務邏輯在 Core 層
- 資料存取在 Infrastructure 層

### 2. 介面隔離

- 定義清晰的介面契約
- 依賴介面而非具體實作
- 便於替換實作

### 3. 錯誤處理

- 使用自定義異常
- 全域異常處理中介軟體
- 結構化日誌記錄

### 4. 驗證

- 使用 FluentValidation
- 在 API 層進行驗證
- 提供清晰的錯誤訊息

## 擴展指南

### 新增功能模組

1. 在 `Core/Entities/` 建立實體
2. 在 `Core/DTOs/` 建立 DTO
3. 在 `Infrastructure/Data/` 配置 DbContext
4. 在 `Endpoints/` 建立 API 端點
5. 在 `Validators/` 建立驗證器
6. 在 `Extensions/` 註冊服務

### 新增外部服務

1. 在 `Core/Interfaces/` 定義介面
2. 在 `Infrastructure/External/` 實作介面
3. 在 `Extensions/ServiceCollectionExtensions.cs` 註冊
