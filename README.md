# ContainerLearning / Local_K8s_Study

個人的 Kubernetes 與 Azure AKS 學習專案，以三套獨立的 .NET 10 ASP.NET Core Web API，練習從 Docker、Docker Compose 到 Kubernetes 與 Helm 的部署及管理。

學習重點包含 Deployment、Service、Scaling、Self-healing、Rolling Update、Rollback、Helm Chart 與 Release。API 採 Controller-based 設計與 In-Memory 範例資料，沒有資料庫或服務間呼叫。

## 學習進度

依 [ImplementationPlan.md](ImplementationPlan.md) v1.9 的使用者驗收紀錄：

| Phase | 主題 | 狀態 |
|---|---|---|
| 1 | ASP.NET Core Web API | 已完成 |
| 2 | Docker Container | 已完成 |
| 3 | Docker Compose | 已完成 |
| 4 | Local Kubernetes | 已完成 |
| 5 | Scaling、Self-healing、Rolling Update / Rollback | 已完成 |
| 6 | Helm install、upgrade、rollback | 已完成 |
| 7 | Azure AKS | 尚未開始 |

下一步為 **P7-01：AKS 架構與 Local Kubernetes 差異**，等待明確要求後才開始。Azure 資源、權限及費用尚未核准。

完整需求、驗收證據與接續點以 [ImplementationPlan.md](ImplementationPlan.md) 為準；Codex 協作規則見 [AGENTS.md](AGENTS.md)。本文件提供專案導覽，不另行維護正式進度。

## 環境與工具

- Windows 11、PowerShell、.NET 10 SDK
- Docker Desktop（Linux Containers）及 Docker Compose
- Docker Desktop Kubernetes、kubectl；Context：`docker-desktop`
- Kubernetes Namespace：`local-k8s-study`
- Helm（Phase 6 已確認使用 v4.3.3）

## 目錄

```text
ContainerLearning.slnx       既有 Solution
src/
  Products.Api/             Products API 與獨立 Dockerfile
  Orders.Api/               Orders API 與獨立 Dockerfile
  Customers.Api/            Customers API 與獨立 Dockerfile
  ContainerLearning.Api/    保留的前置實驗專案
compose.yaml                三套 API 的 Compose 設定
k8s/                        三套 API 的 Deployment 與 Service
helm/products-api/          Products API 的 Helm Chart
Dockerfile                  保留的前置實驗 Dockerfile
.dockerignore               Docker Build Context 排除規則
ImplementationPlan.md       正式需求、驗收紀錄與接續點
AGENTS.md                   Codex 協作指引
```

## 正式 API

| 服務 | GET 列表 | GET 單筆 | Docker / Compose 本機 Port | 初始 Image |
|---|---|---|---:|---|
| Products.Api | `/api/products` | `/api/products/{id}` | 5001 | `products-api:1.0.0` |
| Orders.Api | `/api/orders` | `/api/orders/{id}` | 5002 | `orders-api:1.0.0` |
| Customers.Api | `/api/customers` | `/api/customers/{id}` | 5003 | `customers-api:1.0.0` |

存在的 ID 回傳資料，不存在的 ID 回傳 `404`。三套正式 Dockerfile 都以 Repository 根目錄為 Build Context，採官方 .NET 10 SDK / ASP.NET Runtime 多階段建置，容器內使用 HTTP `8080`。

## 本機執行 API

在 Repository 根目錄，依需要選擇服務並於各自的 PowerShell 視窗執行：

```powershell
dotnet run --project src/Products.Api/Products.Api.csproj --no-launch-profile --urls http://localhost:5001
dotnet run --project src/Orders.Api/Orders.Api.csproj --no-launch-profile --urls http://localhost:5002
dotnet run --project src/Customers.Api/Customers.Api.csproj --no-launch-profile --urls http://localhost:5003
```

啟動後可開啟對應的列表路徑，例如 `http://localhost:5001/api/products`。若 Docker 或 Compose 已占用相同本機 Port，先決定使用哪種執行方式。

## Docker Compose

若本機已有三套已驗收的 `1.0.0` Images，且 `5001`、`5002`、`5003` 未被其他程序或容器占用，可在根目錄執行：

```powershell
docker compose up -d --no-build --pull never
```

三套服務分別透過上表的本機 Port 存取。此指令使用既有 Images，不會重新建置；目前原始碼與歷史 Image 的差異見下節。

## Kubernetes 與 Helm 實驗紀錄

手動部署的三套 Service 均為 `ClusterIP`，Service Port `80` 對應 Container Port `8080`。歷史驗收透過 `port-forward` 存取：

| 部署方式 | Service | 本機轉送 Port | API 路徑 |
|---|---|---:|---|
| 手動 YAML | `products-api` | 18081 | `/api/products` |
| 手動 YAML | `orders-api` | 18082 | `/api/orders` |
| 手動 YAML | `customers-api` | 18083 | `/api/customers` |
| Helm Release `products-helm` | `products-helm-products-api` | 18084 | `/api/products` |

上述 Port 需要對應的 `port-forward` 程序持續執行。Helm 資源與手動部署共存，使用不同的資源名稱及 selectors。

本機實驗使用 `imagePullPolicy: Never`，所需 Image 必須先存在於 Kubernetes Node 的 Image Store；Docker 中已有 Image 不代表 Node 一定可用。部署與 Image 匯入方式請依實作計畫逐步進行。

以下為最後驗收紀錄，並非即時叢集狀態：

- 手動 Products Deployment 在 Rollback 後使用 `products-api:1.0.0`、3 Replicas；`k8s/products-deployment.yaml` 仍為 `replicas: 1`，重新套用會將副本數設定為 1。
- Helm Release 在 Rollback 後為 1 Replica；本機 `helm/products-api/values.yaml` 仍為 `replicaCount: 2`，以目前設定執行 upgrade 會將副本數設定為 2。
- Products 原始碼保留 Phase 5 的 `X-App-Version: 1.1.0` Header 修改。叢集 Rollback 不會回復本機原始碼；重新建置目前程式不會重現原始 `1.0.0` Image 的行為，版本實驗請依計畫使用明確 Tag。

Docker、Kubernetes、Helm 與 Azure 操作由使用者執行及驗收。既有前置實驗與資源保留；Azure AKS 操作須先完成費用與資源建立同意。
