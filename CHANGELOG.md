# 變更日誌 (CHANGELOG)

所有重要變更都會記錄在此文件中。

格式基於 [Keep a Changelog](https://keepachangelog.com/zh-TW/1.0.0/)，
版本編號遵循 [語義化版本](https://semver.org/lang/zh-TW/)。

## [1.0.0] - 2026-01-20

### 新增
- ✨ 初始專案模板發布
- 📦 整合 FastEndpoints 7.2.0 作為 API 框架
- 📦 整合 Entity Framework Core 8.0
- 📦 整合 Serilog 結構化日誌
- 📦 整合 Radzen.Blazor 8.6.3 UI 組件
- 📦 整合 FluentValidation 12.1.1
- 🏗️ 實作輕量級 DDD 分層架構
- 📝 Repository Pattern 實作
- 📝 Options Pattern 配置管理
- 📝 Extension Methods 組織服務註冊
- 📝 全域異常處理中介軟體
- 📚 完整的專案文檔
  - README.md - 專案使用指南
  - architecture.md - 架構說明
  - tech-stack.md - 技術棧文檔
  - fastendpoints-guide.md - FastEndpoints 使用指南
  - project-checklist.md - 專案檢查清單
  - version-info.md - 版本資訊

### 範例實作
- 🎯 Product 實體範例
- 🎯 CRUD API 端點範例
- 🎯 FluentValidation 驗證器範例
- 🎯 Repository 實作範例

### 技術細節
- **Framework**: ASP.NET Core 8.0
- **Database**: Entity Framework Core 8.0 + SQL Server
- **API**: FastEndpoints 7.2.0
- **Logging**: Serilog 3.1.1
- **UI**: Radzen.Blazor 8.6.3
- **Validation**: FluentValidation 12.1.1

### 文檔
- 📖 架構設計文檔
- 📖 技術棧使用說明
- 📖 FastEndpoints 7.x API 變更指南
- 📖 專案啟動檢查清單
- 📖 最佳實踐建議

### 配置
- ⚙️ Serilog 日誌配置（Console + File）
- ⚙️ EF Core 連接重試機制
- ⚙️ Swagger/OpenAPI 文檔
- ⚙️ 軟刪除全域查詢過濾器

---

## 版本說明

### 版本格式

版本號格式：`主版本.次版本.修訂號`

- **主版本**：不相容的 API 變更
- **次版本**：向下相容的功能新增
- **修訂號**：向下相容的問題修正

### 變更類型

- `新增` - 新功能
- `變更` - 現有功能的變更
- `棄用` - 即將移除的功能
- `移除` - 已移除的功能
- `修正` - 錯誤修正
- `安全性` - 安全性相關變更

---

## 未來版本規劃

### [1.1.0] - 規劃中

#### 計劃新增
- 🧪 單元測試範例
- 🧪 整合測試範例
- 🔐 身份驗證範例（JWT）
- 🔐 授權策略範例
- 📊 健康檢查端點
- 🚀 Docker 支援
- 📈 效能監控範例

#### 計劃改進
- 📝 更多 Endpoint 範例
- 📝 進階 Repository Pattern 用法
- 📝 快取實作範例
- 📝 背景任務範例

---

## 參考連結

- [專案文檔](README.md)
- [版本資訊](docs/version-info.md)
- [FastEndpoints 文檔](https://fast-endpoints.com/)
