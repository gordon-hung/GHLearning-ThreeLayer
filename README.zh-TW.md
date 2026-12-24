# ghlearning-three-layer-sample

[![.NET](https://github.com/gordon-hung/ghlearning-three-layer-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-three-layer-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-three-layer-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-three-layer-sample)

[English](README.md) | **繁體中文**

以經典 **三層式架構**（表示層、業務邏輯層、資料存取層）組織的使用者管理 Web API。三層架構模型是邏輯設計的基礎框架，各層不一定對應到網路上不同計算機的實體位置，而是應用程式的邏輯層級；應用程式的實體拓撲可以依系統需求而變化。

## 專案

### 1. ApiService：表示層
`GHLearning.ThreeLayerSample.ApiService` 負責處理用戶端的 API 請求並回傳結果。
- 接收網頁、行動應用等用戶端的 HTTP 請求（GET、POST、PATCH 等），透過 MediatR 轉交服務層。
- 驗證請求的有效性，回傳錯誤或成功訊息。
- 將服務層的結果格式化為 JSON 回傳。

### 2. Core：共用基礎
`GHLearning.ThreeLayerSample.Core` 包含其他各層共用的介面與元件。
- 定義 `IUserRepository`、`IUserLogRepository`、`IPasswordHasher`、`IAesCryptography` 等介面，供其他層實作或使用。
- 提供跨層共用功能：BCrypt 密碼雜湊、AES-CBC 加密、循序 GUID 與使用者 ID 產生器、DI 註冊。

### 3. Migrations：資料庫結構
`GHLearning.ThreeLayerSample.Migrations` 以 Entity Framework Core migrations 管理資料庫結構的變更。
- 資料模型變更時產生遷移腳本。
- 確保資料庫結構與應用程式模型保持一致。

### 4. Repository：資料存取層
`GHLearning.ThreeLayerSample.Repository` 實作 **Repository 設計模式**，將資料存取邏輯與業務邏輯分離。
- 以 EF Core 實作 `UserRepository` 與 `UserLogRepository`（`SampleContext`、MySQL）。
- 隔離資料庫細節，讓服務層不必直接處理資料庫邏輯，也讓資料存取可用 Mock 進行單元測試。
- 以 Scrutor 掃描組件註冊。

### 5. Service：業務邏輯層
`GHLearning.ThreeLayerSample.Service` 以 MediatR 請求處理器（`UserAddRequestHandler`、`UserGetRequestHandler`、`UserUpdateNickNameRequestHandler`）實作業務邏輯。
- 實作資料驗證、計算與業務流程。
- 呼叫 Repository 層取得或更新資料。
- 將結果回傳給 ApiService。

### 總結
- **ApiService** 是表示層，處理用戶端請求、呼叫業務邏輯並回傳結果。
- **Core** 定義其他各層共用的介面與服務。
- **Migrations** 讓資料庫結構與模型保持一致。
- **Repository** 實作資料庫操作。
- **Service** 實作業務邏輯並呼叫 Repository 層。

## 端點

路由為小寫（`LowercaseUrls = true`）。

| 方法 | 路徑 | 說明 |
|---|---|---|
| `POST` | `/api/users` | 建立使用者 |
| `GET` | `/api/users/{account}` | 取得使用者 |
| `PATCH` | `/api/users/{account}/nickname` | 更新使用者暱稱 |

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 MySQL（連線字串為 `appsettings.Development.json` 中的 `MySql`）。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.ThreeLayerSample.ApiService
```

若要在啟動時建立範例使用者 `gordon` 與 `andy`，請以環境變數 `SeedUserPassword` 設定他們的密碼。未設定時不會建立任何使用者；請勿將密碼 commit 進儲存庫。

不需要 MySQL 伺服器：測試使用 EF Core in-memory provider 與替身。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
