# Local_K8s_Study — 實作計畫與進度紀錄

> 本文件是本專案的單一進度與需求依據（Single Source of Truth）。新對話必須先讀取本文件，再依「接續點」開始。不得僅憑舊對話或記憶重新規劃專案。

| 項目 | 內容 |
|---|---|
| 文件版本 | v1.9 |
| 最後更新 | 2026-12-29（Asia/Taipei） |
| 專案名稱 | Local_K8s_Study |
| 本機方案位置 | `C:\labs\ContainerLearning` |
| 目前正式階段 | Phase 6：Helm（已完成；Phase 7 尚未開始） |
| 下一個待執行步驟 | **P7-01：AKS 架構與 Local Kubernetes 差異**（NOT STARTED，等待使用者明確要求） |
| 目前狀態 | Phase 6 DONE — P6-01 至 P6-06 已由使用者確認，依其驗收結果完成 P6-07 結案；保留現有資源，暫不開始 Phase 7 |

---

## 1. 專案目標與角色

ChatGPT 擔任 .NET、Docker、Kubernetes 與 Azure AKS 技術導師，以繁體中文教學，保留技術名詞與軟體介面的英文名稱。

透過實際建立三套獨立 ASP.NET Core Web API，依序學習 Docker、Docker Compose、本機 Kubernetes、進階運維操作、Helm，最後將相同的應用程式部署到 Azure AKS。

重點不是開發複雜的商業系統，也不是單純學習 Docker，而是理解 **Kubernetes 如何管理多套容器化應用程式**。

學習內容：

- Container、Container Image、Dockerfile、Port Mapping、Container Lifecycle
- Docker Compose 多容器管理
- Kubernetes Cluster、Node、Namespace、Pod、Deployment、Service
- Scaling、Self-healing、Rolling Update、Rollback
- Helm Chart、values.yaml、install、upgrade、rollback
- Azure Kubernetes Service（AKS）、Node Pool、ACR、Azure Networking、RBAC、Azure Identity
- Docker、Kubernetes、AKS 三者的差異及其部署模式

### 1.1 學習重心與協作方式（v1.4 補充）

使用者確認學習重點集中在 Kubernetes 及後續階段。Phase 2（Docker）與 Phase 3（Docker Compose）仍需完成原有驗收，但以精簡操作建立基礎；Phase 4–7 則保留原理、實作與觀察過程。

| 角色 | 責任 |
|---|---|
| ChatGPT | 技術教學、安排當前步驟、理解原理、根據使用者回報確認驗收、更新完整進度文件 |
| Codex | 依目前步驟與根目錄 AGENTS.md 實作必要的 Dockerfile、Compose YAML、Kubernetes manifests、Helm Chart、或當前步驟必要的程式修改 |
| 使用者 | 管理 Git、執行 Docker/Compose/kubectl/Helm/Azure 操作、觀察實際結果、確認驗收 |

Codex 採最小必要實作，不自行執行部署或破壞性指令、不假設驗收成功。原有 Phase、步驟 ID、順序、驗收條件及安全門檻保留。若使用者日後明確要求合併 Phase 2–3 的同質性操作，才可調整該輪教學安排，仍需保留各步驟的驗收證據與狀態，不得跳過任何驗收。

### 1.2 Git 版控與協作文件

Phase 1 已完成驗收，是初始 Git Baseline。Phase 2 前由使用者在 `C:\labs\ContainerLearning` 初始化 Git（若已有 Repository 則沿用）、準備 .gitignore、建立初始 commit，並切換至 `feature/docker`。使用簡化的 feature branch 流程，不另建 develop 分支。

| Branch | 範圍 |
|---|---|
| main | 已完成驗收的穩定版本 |
| feature/docker | Phase 2 |
| feature/docker-compose | Phase 3 |
| feature/kubernetes | Phase 4–5 |
| feature/helm | Phase 6 |
| feature/aks | Phase 7 |

每個對應範圍驗收完成後，由使用者提交變更並合併回 main（建議 `git merge --no-ff`）；下個 feature branch 從更新後的 main 建立。Phase 4、5 共用 feature/kubernetes，可各自提交，兩者完成後再合併。Codex 未經要求不得自行 commit、merge、push、刪除或切換分支。

Repository 根目錄保存 `AGENTS.md`（Codex 協作指引）與 `ImplementationPlan.md`（正式需求和進度唯一依據）。每次取得新版 ImplementationPlan.md 後，同步覆蓋 Repository 與 ChatGPT 專案中的舊版本；AGENTS.md 不另維護進度狀態。不得提交機密資料、憑證或 .NET / IDE 產出檔案。

v1.4 僅準備文件與 Git 操作流程，當時 Git 初始化、初始 commit 及 feature/docker 建立均待確認。Phase 2 實作期間，使用者確認目前分支為 feature/docker，Git 狀態亦顯示相同分支；初始 commit 的個別結果未另行驗收。Phase 2 的提交、合併及後續分支建立仍由使用者管理，Codex 未執行這些操作。

## 2. 技術規格與範圍

- Windows 11、Visual Studio、C#、.NET 10（不升級至其他 .NET 版本）
- Controller-based ASP.NET Core Web API、RESTful API，採用簡單的 In-Memory 測試資料。
- 每套 API 必須可以獨立建置、啟動和測試。
- API 的資料結構和測試資料以簡單、可理解為原則。
- 初期不導入 Database、SQL Server、EF Core、Redis、Vue、JWT、API Gateway、複雜分層或額外套件。
- 所有程式、測試資料及憑證均限自行建立的本機範例；禁止使用 PwC 內部程式碼、企業憑證或機密資料。
- 不自行加入未經確認的功能或改變學習順序。

### 2.1 三套正式 API

| 專案 | HTTP Method | Endpoint | Docker Compose 本機 Port |
|---|---|---|---:|
| Products.Api | GET | /api/products | 5001 |
| Products.Api | GET | /api/products/{id} | 5001 |
| Orders.Api | GET | /api/orders | 5002 |
| Orders.Api | GET | /api/orders/{id} | 5002 |
| Customers.Api | GET | /api/customers | 5003 |
| Customers.Api | GET | /api/customers/{id} | 5003 |

單筆查詢存在的 ID 回傳對應資料；不存在的 ID 以一般 RESTful 方式回傳 404。各服務使用獨立的程式與資料，不要求互相呼叫。

### 2.2 預計目錄結構

以下為目標結構，不代表所有檔案已經建立。依 Phase 逐步新增，不能為了符合目錄圖而提前開發。

```text
C:\labs\ContainerLearning\
├── ContainerLearning.sln / ContainerLearning.slnx
├── src\
│   ├── Products.Api\
│   │   ├── Controllers\
│   │   ├── Products.Api.csproj
│   │   └── Dockerfile
│   ├── Orders.Api\
│   │   ├── Controllers\
│   │   ├── Orders.Api.csproj
│   │   └── Dockerfile
│   └── Customers.Api\
│       ├── Controllers\
│       ├── Customers.Api.csproj
│       └── Dockerfile
├── compose.yaml
├── k8s\
├── helm\
└── .dockerignore
```

原始需求寫明 `ContainerLearning.sln`；使用者已執行 `dotnet new sln`，但實際產生的副檔名尚未取得明確證據。既有 Solution 可直接沿用，不擅自更名、轉換格式或重建。後續使用能沿用現有 Solution 的指令，若必須確認檔名再做最小必要確認。

> 目前另有前置實驗專案 `src/ContainerLearning.Api`、根目錄 Dockerfile 與既有 Image。它們不屬於三個正式 API；保留現況，待使用者明確同意後才處理移除、移動或重整。

## 3. 教學與安全規範（每次對話均適用）

1. **一次只進行一個步驟**：每次回覆只提供目前唯一需要執行的步驟。若一個步驟包含數個直接相關指令，可以同時列出，但不得提前提供下一個步驟。Phase 1 例外：依使用者明確要求，P1-03 至 P1-11 合併為兩輪（建立、實作與建置；統一啟動與驗收），保留原步驟 ID 及驗收條件；其他 Phase 不受此例外影響。
2. 每個操作回覆使用固定格式：

   - **Step [步驟 ID]：步驟名稱**
   - **目的：** 說明此步驟為什麼需要。
   - **操作：** 提供具體介面操作、PowerShell 指令或完整且可執行的程式碼。
   - **預期結果：** 成功時應看到的輸出或行為。
   - **確認：** 請使用者回覆成功、貼上執行結果或截圖。

3. 等待使用者確認成功才完成該步驟，不可自行進入下一個步驟。若遇到錯誤，維持相同 ID，先排除問題。
4. 不重新檢查已確認的環境和已完成的操作；只在新的問題確實需要時做最小必要檢查。
5. 以實際畫面為準：如 Visual Studio、Docker Desktop、Kubernetes 介面不同，先根據使用者的截圖判斷，不猜測不存在的選項。
6. 程式碼應可實際編譯、執行，使用 .NET 10，不使用過時 API；相容性問題優先查閱 Microsoft、Kubernetes、Docker 或 Helm 官方文件。
7. 不進行不必要的測試、驗證或擴充。使用者人工執行，ChatGPT 不假裝已執行或驗收。使用者於 P1-02 完成時明確要求精簡確認：後續僅提供必要的操作與驗收，避免額外確認指令；如有問題，由使用者主動提出。
8. 涉及資料刪除（包含移除實驗資源）、系統設定重大變更、權限異動、雲端費用等操作，先說明影響並等待確認。
9. Local Kubernetes 階段不得建立 Azure 資源。進入 Azure AKS 前先說明可能費用，取得使用者同意後才能提供建立資源的操作。
10. 優先使用已啟用的 Docker Desktop Kubernetes。不擅自安裝 kind、Minikube、Helm 或其他工具；Helm 視 Phase 6 的實際進度確認。
11. 每次完成步驟後更新本文件的「接續點」、「步驟狀態」及「實作紀錄」。除非使用者明確要求修改，原始需求與教學規則不應被刪除或改寫。
12. 使用者要求暫停或先解釋原理時，停止提供後續操作，直到使用者要求繼續。
13. 依第 1.1 節與 AGENTS.md 分工，Codex 可在當前步驟協助實作檔案；使用者執行容器化及 Kubernetes 等部署操作並驗收。已確認的歷史證據、步驟 ID 與安全規則不變。

## 4. 已確認的環境與前置實驗

下表是已取得的歷史證據，表示當時確認的狀態；不需要為了新對話重新執行相同檢查。

| 項目 | 狀態 | 依據或備註 |
|---|---|---|
| Windows 11 | CONFIRMED | 使用者確認 |
| RAM 32 GB | CONFIRMED | 使用者確認 |
| Visual Studio | CONFIRMED | 已安裝 |
| .NET 10 SDK | CONFIRMED | 建立及執行 API 成功 |
| Docker Desktop | CONFIRMED | Docker Image/Container 建置與啟動成功 |
| Docker Desktop Kubernetes | CONFIRMED | 已啟用，Context 為 `docker-desktop` |
| kubectl | CONFIRMED | 已可正常執行 |
| Kubernetes Version | CONFIRMED | v1.36.4 |
| Kubernetes Node | CONFIRMED | `desktop-control-plane`，Ready |
| kube-system Pods | CONFIRMED | 當時列出的系統 Pods 均為 Running |
| Namespace | CONFIRMED | 已建立 `local-k8s-study` |
| Nginx Deployment | CONFIRMED | 已建立 deployment/nginx，1/1 Ready |
| Nginx Pod | CONFIRMED | 1/1 Running |
| Nginx Port Forwarding | CONFIRMED | localhost:8080，瀏覽器顯示 Welcome to nginx!；為歷史驗證 |
| Helm | CONFIRMED | 使用者確認 Windows 已安裝 Helm v4.3.3；Phase 6 install、upgrade、rollback 已驗收 |
| Azure AKS | NOT STARTED | Phase 7 再開始 |

### 4.1 已完成的前置成果

- [x] 透過 `dotnet new sln -n ContainerLearning -o C:\labs\ContainerLearning` 建立 Solution。
- [x] 建立及加入前置實驗專案 `src/ContainerLearning.Api`，.NET 10 API 可正常啟動。
- [x] 建立根目錄 Dockerfile（.NET 10 SDK / ASP.NET 10 Runtime 多階段建置）與 .dockerignore。
- [x] 建置 Image：`containerlearning-api:1.0.0`。
- [x] 使用 Docker Container 於本機 8080 啟動與測試 API，使用者已確認成功。
- [x] 完成 Docker Desktop Kubernetes 與 Nginx Deployment 的基本環境驗證。

前置實驗已達成環境驗證目的，但本身 **不代表正式的 Phase 2、Phase 4 已完成**。三套正式 API 已另於 Phase 1 建立並驗收、Phase 2 完成正式容器化驗收；Phase 4 的正式 Kubernetes 部署已另依路線完成驗收，詳見第 5.5 節。

尚未確認現有實驗 Container 是否已停止，或 Nginx Port Forwarding 是否仍在執行。若後續發生 Port 衝突，才依實際情況確認，不提前清理或重做。

## 5. 狀態與接續點

狀態定義：

| 狀態 | 意義 |
|---|---|
| DONE | 已由使用者確認成功 |
| READY | 下一個可執行步驟，尚未開始或等待使用者執行 |
| IN PROGRESS | 已提供操作，等待完成結果 |
| BLOCKED | 有問題需排除，不得跳到後續步驟 |
| NOT STARTED | 尚未開始 |
| NA | 經使用者確認不適用，並記錄原因 |

### 5.1 Phase 總覽

| Phase | 名稱 | 狀態 |
|---|---|---|
| 1 | ASP.NET Core Web API | DONE |
| 2 | Docker Container | DONE（P2-01 至 P2-10 已由使用者驗收；資源保留） |
| 3 | Docker Compose | DONE（P3-01 至 P3-05 已由使用者驗收；容器與 Images 保留） |
| 4 | Local Kubernetes | DONE（P4-01 沿用前置驗證；P4-02 至 P4-09 已由使用者驗收，資源保留） |
| 5 | Kubernetes Advanced Practice | DONE（P5-A01 至 P5-C05 已驗收，P5-01 結案；資源保留） |
| 6 | Helm | DONE（P6-01 至 P6-06 已驗收，P6-07 結案；資源保留） |
| 7 | Azure AKS | NOT STARTED |

### 5.2 當前接續點（每次進度變更必須修改）

- **最後已完成：** P6-07 — 依使用者對 P6-01 至 P6-06 的確認完成 Phase 6 結案。products-helm 的 install、upgrade、rollback 均已驗收；Rollback 後 Deployment products-helm-products-api Rollout 成功、READY 1/1。
- **下一個待執行：** P7-01 — AKS 架構與 Local Kubernetes 差異（NOT STARTED）。本次暫不開始 Phase 7，等待使用者明確要求；Azure 資源建立、費用與權限同意仍須依 P7-02、P7-03 處理。
- **目前問題：** 無已知阻礙。Helm Deployment 在 Rollback 後為 1 Replica，但本機 helm/products-api/values.yaml 仍為 replicaCount: 2；後續直接使用該檔 upgrade 會再次調整為 2。既有手動 Products Deployment 最後已驗收為 3 Replicas、Image 1.0.0，Phase 6 未修改或重驗；k8s/products-deployment.yaml 仍為 replicas: 1。本機 ProductsController 保留 1.1.0 Header 修改。保留現有資源，不假設 port-forward 程序持續執行。
- **待決策事項：** Phase 6 已確認採手動部署與 Helm Release 共存，不接管既有資源。Phase 7 的資源、區域、權限及費用尚未規劃或核准；前置實驗專案與根目錄 Dockerfile 的最終去留仍待使用者決定。Git 提交、合併與分支管理由使用者負責，目前分支與合併狀態未重新確認。
- **使用者確認：** P6-01 已驗收，Windows 安裝 Helm v4.3.3；P6-02 檔案與 P6-03 共存規劃已確認；P6-04 Helm 顯示 deployed、Rollout 成功、API 回傳 200 與正常 JSON；P6-05 upgrade 顯示 deployed、Rollout 成功、READY 2/2；P6-06 rollback 與 Rollout 成功、READY 1/1。依回報記錄，不補造完整輸出、Release revision 編號或 Rollback 後未回報的 API 結果。歷史 Phase 5 證據保留於第 5.6 節，Phase 6 詳見第 5.7 節與第 7 節。
- **禁止提前執行：** 不開始 Phase 7 教學或操作，等待使用者明確要求；未完成費用與資源建立同意前，不建立 Azure 資源或調整權限。不停止、移除或接管現有資源，不自行執行 Helm、Docker、kubectl 或 Git 提交、合併、推送、切換分支。

### 5.3 Phase 2 已驗收的正式容器設定

| API | Dockerfile | Image | Container 名稱 | 本機 Port → 容器 Port | HTTP 驗收 |
|---|---|---|---|---|---|
| Products.Api | src/Products.Api/Dockerfile | products-api:1.0.0 | products-api | 5001 → 8080 | GET /api/products 成功 |
| Orders.Api | src/Orders.Api/Dockerfile | orders-api:1.0.0 | orders-api | 5002 → 8080 | GET /api/orders 成功 |
| Customers.Api | src/Customers.Api/Dockerfile | customers-api:1.0.0 | customers-api | 5003 → 8080 | GET /api/customers 成功 |

三套 Dockerfile 均以 Repository 根目錄為 Build Context，採官方 .NET 10 SDK / ASP.NET 10 Runtime 多階段建置、Release publish、HTTP 8080 及非 root 的 app 使用者。既有根目錄 Dockerfile、.dockerignore、前置實驗與 API 功能均保留。建置、啟動及 HTTP 驗收由使用者執行；P2-10 回報時三個正式 Container 均為 Up，使用者決定保留所有資源，未進行停止或移除。

### 5.4 Phase 3 已驗收的 Compose 設定與資源狀態

根目錄 `compose.yaml` 宣告 `products-api`、`orders-api`、`customers-api` 三套 services，沿用第 5.3 節的 Image 名稱、Tag、各自 Dockerfile、Repository 根目錄 Build Context（`context: .`）與 Port Mapping。未指定 `container_name`，由 Compose 產生容器名稱；不沿用 Phase 2 手動建立的容器。

P3-02 已先說明既有 Phase 2 容器的 Port 衝突，提供由使用者停止原容器、保留容器與 Images，再以 `docker compose up -d --no-build --pull never` 使用既有本機 Images 啟動的操作；使用者回報三套 Compose 服務均為 Up，原容器個別停止狀態未另行取得輸出。P3-04 使用 `docker compose stop` 與 `docker compose start`，使用者確認停止及重新啟動成功，三套服務恢復 Up。結案時依使用者要求保留所有現有容器與 Images，未提供或執行 down、rm、rmi 或 prune。

Phase 3 期間未修改已驗收的 API、Dockerfile、前置實驗或既有 .dockerignore，未要求重新建置 Images。Phase 3 結案當時，正式 Kubernetes 部署與 Image 可用性仍待 Phase 4 驗收；後續完成結果見第 5.5 節。

### 5.5 Phase 4 已驗收的 Kubernetes 設定與資源狀態

沿用 Docker Desktop Kubernetes 的 `docker-desktop` Context、`desktop-control-plane` Node 與 `local-k8s-study` Namespace。P4-02 使用者確認三套正式 Images 已匯入該 Node 的 containerd Image Store；三套 Deployment 均使用 `imagePullPolicy: Never`，直接使用 Node 本機 Image。

| API | Deployment YAML | Service YAML | Image | Pod labels / Service selector | 驗收 URL |
|---|---|---|---|---|---|
| Products | k8s/products-deployment.yaml | k8s/products-service.yaml | products-api:1.0.0 | app: products-api | http://localhost:18081/api/products |
| Orders | k8s/orders-deployment.yaml | k8s/orders-service.yaml | orders-api:1.0.0 | app: orders-api | http://localhost:18082/api/orders |
| Customers | k8s/customers-deployment.yaml | k8s/customers-service.yaml | customers-api:1.0.0 | app: customers-api | http://localhost:18083/api/customers |

各 Deployment 與 Container 名稱依序為 `products-api`、`orders-api`、`customers-api`，均為 `replicas: 1`、Container Port `8080`，Deployment selector 與 Pod labels 一致。各 Service 使用相同名稱、型別為 `ClusterIP`，以 selector 對應各自 Pod，Service Port `80` 導向 Pod Port `8080`。

Codex 僅逐步新增上述六份 YAML；部署、port-forward 與 HTTP 驗收均由使用者自行執行。使用者分別確認三套 Pods 為 `1/1 Running`，並透過 Service 配合 port-forward 的本機 `18081:80`、`18082:80`、`18083:80` 取得 HTTP `200` 與正常 JSON，避開既有 Compose 的 `5001`、`5002`、`5003`。

P4-09 依既有結果確認 Phase 4 完成，不重測。依使用者要求保留現有 Deployments、Services、Pods、Namespace、容器、Images 與前置實驗資源，未執行停止、刪除或清理；port-forward 程序是否持續執行未另行確認。本階段未修改既有 API、Dockerfile 或 compose.yaml，未執行 Git 操作或建立 Azure 資源。Phase 4 結案當時 Phase 5 尚未開始；後續完成結果見第 5.6 節。

### 5.6 Phase 5 已驗收的實驗與結案狀態（v1.8）

沿用 docker-desktop Context、local-k8s-study Namespace 與 desktop-control-plane Node。以下依本次對話的使用者回報及截圖整理，不重新執行已驗收實驗。

| 實驗 | 步驟 | 驗收結果與證據 |
|---|---|---|
| Scaling | P5-A01、P5-A02 | Products Deployment 從 1 Replica 擴充至 3，完成 Pods 與期望副本數觀察。使用者於本次對話開始時確認兩步均已驗收；未提供當時完整指令輸出，不補造細節。 |
| Self-healing | P5-B01、P5-B02 | 已完成刪除 Pod 影響說明、同意與替代 Pod 恢復期望副本數的實驗。使用者於本次對話開始時確認兩步均已驗收；未提供被刪 Pod 名稱或完整輸出，不補造細節。 |
| 新版程式與 Image | P5-C01、P5-C02 | ProductsController 的 GET 列表與單筆 actions 加入 X-App-Version: 1.1.0，保留原有資料、路由、模型與狀態碼邏輯；Release Build 成功，0 警告、0 錯誤，使用者完成驗收。使用者建置 products-api:1.1.0，並確認 docker.io/library/products-api:1.1.0 已匯入 Node 的 containerd k8s.io Image Store。 |
| Rolling Update | P5-C03、P5-C04 | 使用者更新 Deployment Image 至 1.1.0；截圖顯示新 ReplicaSet 7d68c884ff 的三個 Pods 陸續 1/1 Running，舊 ReplicaSet 5b9bcc56c6 的 Pods 逐步終止，Deployment 最終 READY 3/3、UP-TO-DATE 3、AVAILABLE 3。使用者回報 Rollout 成功，/api/products 與 /api/products/1 均為 HTTP 200，X-App-Version 均為 1.1.0。 |
| Rollback | P5-C05 | 已說明回復舊 Pod template、維持 3 Replicas 與本機程式碼不回復的影響，由使用者執行。截圖顯示 successfully rolled out，三個 Products Pods 使用 products-api:1.0.0 且 Running；經重啟 Service port-forward 後，兩個 GET endpoints 均為 HTTP 200，X-App-Version 不存在，符合原始 1.0.0 行為。目標 revision 編號未取得明確紀錄，不假設編號。 |

**結案時的狀態與保留範圍：**

- Products 叢集使用 products-api:1.0.0、3 Replicas，imagePullPolicy 維持 Never；現有 Deployment、Service、ReplicaSets 與控制器管理的 Pods 保留，不額外清理。Rolling Update、Rollback 及 Self-healing 中由控制器替換或終止的實驗 Pods 不代表仍存在。
- Orders、Customers 沿用 Phase 4 設定，本輪未修改或重新驗收其部署。既有 Docker/Compose 容器、Images 與前置實驗資源保留，不停止或移除。
- products-api:1.1.0 與既有 1.0.0 Images 保留；匯出 tar 與 Node 內複製檔案未要求清理。新 Image 曾由 /tmp 匯入失敗，改用 /var/tmp/products-api-1.1.0.tar 後使用者確認匯入成功；/tmp 問題根因未確認，不宣稱已修復根因。
- 本機 src/Products.Api/Controllers/ProductsController.cs 仍含 1.1.0 Header 修改；Rollback 僅回復叢集 Pod template，不回復原始碼。Dockerfile、compose.yaml 與 Kubernetes YAML 本輪均未修改；products-deployment.yaml 仍記錄 replicas: 1、Image 1.0.0，與叢集 3 Replicas 不同，後續操作前需注意此差異。
- P5-01 依既有驗收結果結案，未重做 Build、環境檢查或部署。Phase 5 結案當時 P6-01 設為 READY、Helm 尚未確認，未建立 Chart、不操作 Azure、不執行 Git 操作；後續 Phase 6 完成結果見第 5.7 節。

### 5.7 Phase 6 已驗收的 Helm 實驗與結案狀態（v1.9）

使用者確認 Windows 已成功安裝 Helm v4.3.3，P6-01 已驗收。沿用 docker-desktop Context 與 local-k8s-study Namespace；Codex 實作 Chart，使用者自行執行 Helm、kubectl 與 API 驗收。以下依使用者逐步回報記錄，未重新操作叢集或補造輸出。

**Chart 與共存方式：**

- Chart 路徑為 helm/products-api/，包含 Chart.yaml、values.yaml、templates/deployment.yaml、templates/service.yaml；apiVersion: v2、type: application、Chart Version 0.1.0、appVersion: "1.0.0"。
- values 集中管理 replicaCount、image.repository、image.tag、image.pullPolicy、containerPort、service.type 與 service.port。初始 replicaCount: 1；Image 為 products-api:1.0.0、pullPolicy: Never、Container Port 8080；Service 為 ClusterIP、Port 80 導向 8080。
- Release Name 為 products-helm，Deployment 與 Service 名稱均為 products-helm-products-api，與既有手動部署的 products-api 不同。Namespace 不硬編碼於 Chart，由安裝指令指定 local-k8s-study。
- 新 Deployment selector、Pod labels 與 Service selector 均使用 app.kubernetes.io/name: products-api 及 app.kubernetes.io/instance: products-helm；Selector 要求兩者同時符合。新 Pods 不帶既有手動資源使用的 app: products-api，兩組資源各自選取所屬 Pods，不接管、移除或修改既有資源。
- 保持簡單，僅有 Deployment 與 Service，未加入 Ingress、HPA、ServiceAccount、Hooks 或其他非必要功能。

| 步驟 | 驗收結果與證據 |
|---|---|
| P6-02 | 使用者確認四個 Chart 檔案已完成；初始設定沿用既有 Products Deployment/Service 的 Image 與 Ports。 |
| P6-03 | 使用者確認採手動部署與 Helm Release 共存，資源名稱與 Selectors 分離，保留既有 Kubernetes 資源。 |
| P6-04 | 使用者自行安裝 products-helm 至 local-k8s-study，回報 Helm 顯示 deployed、Deployment Rollout 成功，經新 Service 的 port-forward 18084:80 驗收 /api/products 回傳 HTTP 200 與正常 JSON。 |
| P6-05 | Codex 將 values.yaml 的 replicaCount 從 1 改為 2；使用者自行 helm upgrade，回報 deployed、Deployment Rollout 成功、READY 2/2。Image 與 API 程式碼未變更。 |
| P6-06 | 已說明回復至上一個 Release revision 會將副本數從 2 回到 1，由 Kubernetes 終止多出的 Pod，且不回復本機 values.yaml；提供 helm rollback products-helm 0。使用者回報 rollback 成功、Deployment Rollout 成功、READY 1/1。未取得完整 Release history 或 revision 編號，不假設編號；Rollback 後未另行回報 HTTP 驗收結果。 |
| P6-07 | 使用者要求 Phase 6 結案並保留資源；依 P6-01 至 P6-06 的既有確認完成結案，不重做部署、測試或清理，暫不開始 Phase 7。 |

**結案時的狀態與保留範圍：**

- Helm Release products-helm、其 Deployment/Service products-helm-products-api 與目前控制器管理的資源保留；最後回報為 Rollback 成功、READY 1/1，Image 設定沿用 products-api:1.0.0、imagePullPolicy: Never。升降副本數時由控制器建立或終止的 Pod 不代表仍全部存在。
- 本機 helm/products-api/values.yaml 仍為 replicaCount: 2；Rollback 回復 Release 設定，不改寫本機檔案。後續用目前 Chart 執行 upgrade 會再次設定為 2 Replicas，不自動將檔案改回 1。
- 既有手動 Products Deployment/Service products-api 保留，最後已驗收為 3 Replicas；Orders、Customers、Namespace、前置實驗、Docker/Compose 容器與 Images 均保留，Phase 6 未修改或重新驗收它們。
- API、Dockerfile、compose.yaml 與 k8s 目錄未於 Phase 6 修改；保留 Phase 5 的本機原始碼與叢集差異。Chart Version 與 appVersion 維持 0.1.0、1.0.0，本次以副本數差異驗收 upgrade/rollback。
- 安裝時 API 已回傳 200；不假設 port-forward 目前持續執行，也不將該歷史結果當作 Rollback 後重新驗收。無已知未解決問題，不要求額外重測。
- Phase 6 已完成；Phase 7 全部步驟維持 NOT STARTED，待使用者明確要求後才開始 P7-01，未建立 Azure 資源或取得費用與資源建立同意。Git 狀態未重查，未自行執行 Git 操作。

---

## 6. 正式實作路線與驗收條件

以下步驟表是教學規劃與進度追蹤清單，**不是要求一次執行全部的指令**。每個步驟由導師在輪到該步驟時提供詳細操作。若某步驟需要拆分，使用子 ID（例如 P1-03a、P1-03b），不得因此跳過驗收。

### Phase 1：ASP.NET Core Web API

**目標：** 建立三套獨立 API，使用 In-Memory 測試資料，理解相同應用在裸機與容器上的差異。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P1-01 | 建立 ContainerLearning Solution | 方案建立成功 | DONE |
| P1-02 | 建立 Products.Api 並加入 Solution | 專案使用 net10.0，Solution 包含 Products.Api | DONE |
| P1-03 | 實作 Products 的 GET endpoints | GET /api/products 與 GET /api/products/{id} | DONE |
| P1-04 | 獨立建置與執行 Products.Api | API 可回傳測試資料 | DONE |
| P1-05 | 建立 Orders.Api 並加入 Solution | 專案使用 net10.0，Solution 包含 Orders.Api | DONE |
| P1-06 | 實作 Orders 的 GET endpoints | GET /api/orders 與 GET /api/orders/{id} | DONE |
| P1-07 | 獨立建置與執行 Orders.Api | API 可回傳測試資料 | DONE |
| P1-08 | 建立 Customers.Api 並加入 Solution | 專案使用 net10.0，Solution 包含 Customers.Api | DONE |
| P1-09 | 實作 Customers 的 GET endpoints | GET /api/customers 與 GET /api/customers/{id} | DONE |
| P1-10 | 獨立建置與執行 Customers.Api | API 可回傳測試資料 | DONE |
| P1-11 | Phase 1 結案 | 三套 API 各自驗收成功；已有證據不重測 | DONE |

**完成條件：** Solution 建立成功，三套正式 API 可獨立執行，六個 GET endpoints 可取得測試資料；非既存 ID 回傳 404。

### Phase 2：Docker Container

**目標：** 將三套 API 分別容器化。解釋 Image 與 Container 的差異、Dockerfile、Port Mapping、Container Lifecycle；在相關步驟中逐步說明多階段建置。

每套 API 擁有自己的 Dockerfile。可先以 `1.0.0` 為初始 Image Tag、容器內 HTTP Port 8080、各服務不同的本機 Port 作為規劃預設；實際依環境與使用者確認決定。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P2-01 | 建立 Products.Api Dockerfile | Dockerfile 對應 Products 專案 | DONE |
| P2-02 | 建置 Products Image | Image 建置成功 | DONE |
| P2-03 | 執行及測試 Products Container | localhost:5001/api/products 可回應 | DONE |
| P2-04 | 建立 Orders.Api Dockerfile | Dockerfile 對應 Orders 專案 | DONE |
| P2-05 | 建置 Orders Image | Image 建置成功 | DONE |
| P2-06 | 執行及測試 Orders Container | localhost:5002/api/orders 可回應 | DONE |
| P2-07 | 建立 Customers.Api Dockerfile | Dockerfile 對應 Customers 專案 | DONE |
| P2-08 | 建置 Customers Image | Image 建置成功 | DONE |
| P2-09 | 執行及測試 Customers Container | localhost:5003/api/customers 可回應 | DONE |
| P2-10 | 管理容器生命週期並結案 | 確認正式 Image 與 Container 狀態；依同意處理停止或移除 | DONE |

**完成條件：** 三個正式 API 各有 Dockerfile、各自有 Container Image、可透過 Docker 啟動並從 localhost 呼叫。依驗收紀錄結案，不重複所有測試。

### Phase 3：Docker Compose

**目標：** 使用同一個 compose.yaml 同時管理三套 API，理解多容器服務設定、啟動、停止及重新啟動。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P3-01 | 建立 compose.yaml | 宣告三套 API services、各自 Image/Build、正確 Port Mapping | DONE |
| P3-02 | 啟動三套 API | Docker Compose 啟動服務成功 | DONE |
| P3-03 | 驗證 Compose endpoints | 5001/api/products、5002/api/orders、5003/api/customers 皆正常 | DONE |
| P3-04 | 停止及重新啟動 Compose 服務 | 整組服務可停止、重新啟動；有移除行為須先說明並同意 | DONE |
| P3-05 | Phase 3 結案 | 使用既有證據確認三套服務由 Compose 管理 | DONE |

正式驗收 URL：

- http://localhost:5001/api/products
- http://localhost:5002/api/orders
- http://localhost:5003/api/customers

**完成條件：** compose.yaml 可啟動三套 API，各端點正常，整組服務可停止及重新啟動。

### Phase 4：Local Kubernetes

**目標：** 將相同三套 API 部署到本機 Docker Desktop Kubernetes。解釋 Cluster、Node、Pod、Deployment、Service、Namespace，以及 Docker 與 Kubernetes 的管理方式差異。

已完成 Cluster、Node、kubectl、Namespace 及 Nginx 驗證，可直接沿用既有證據與 Namespace。本機 Image 是否可直接被 Kubernetes Node 使用，需依當時 Docker Desktop 設定和實際結果處理；如果不能使用，先解釋原因和可選做法，不自行安裝外部工具或建立雲端 Registry。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P4-01 | 確認使用已建立的 Local Cluster 與 Namespace | docker-desktop、Ready Node、local-k8s-study 已由歷史輸出證明，不重做 | DONE（前置驗證） |
| P4-02 | 規劃本機 Image 使用方式 | 確認正式 Images 可供 Cluster 使用；必要時先處理實際 Image 存取問題 | DONE |
| P4-03 | 建立 Products Deployment YAML | Products Pod 達到 Ready | DONE |
| P4-04 | 建立 Products Service YAML | Products API 可透過 Service 存取 | DONE |
| P4-05 | 建立 Orders Deployment YAML | Orders Pod 達到 Ready | DONE |
| P4-06 | 建立 Orders Service YAML | Orders API 可透過 Service 存取 | DONE |
| P4-07 | 建立 Customers Deployment YAML | Customers Pod 達到 Ready | DONE |
| P4-08 | 建立 Customers Service YAML | Customers API 可透過 Service 存取 | DONE |
| P4-09 | 驗證三套 API 並結案 | 依三套 API 的實際 Service 存取方式驗收 | DONE |

預設先從簡單的 Service（例如 ClusterIP 配合 port-forward）開始，具體型別、測試 Port 和進階對外方式於本階段說明後決定。不擅自加入 Ingress、Persistent Volume 或其他非原始需求的資源。

**完成條件：** 使用 kubectl 管理同一 Namespace 的三套 Deployment 和 Service，Pods Ready，三套 API 正常回應。

### Phase 5：Kubernetes Advanced Practice

**目標：** 透過 Products API 觀察 Kubernetes 的期望狀態、控制器、Replica 與更新機制。先解釋原理，再實作。

| ID | 實驗 | 步驟與驗收 | 狀態 |
|---|---|---|---|
| P5-A01 | Scaling | 將 Products Deployment 從 1 Replica 擴充至 3 | DONE |
| P5-A02 | Scaling | 觀察三個 Pods、Ready/Desired Replicas，以及維持指定副本數的行為 | DONE |
| P5-B01 | Self-healing | 說明手動刪除一個 Products Pod 的影響，取得使用者同意 | DONE |
| P5-B02 | Self-healing | 刪除指定 Pod，觀察 Kubernetes 建立替代 Pod 並恢復期望副本數 | DONE |
| P5-C01 | Rolling Update | 修改 Products API 回應，保留可辨識的版本變化 | DONE |
| P5-C02 | Rolling Update | 建立新版本 Image，並依本機 Cluster 的既定方式提供 Image | DONE |
| P5-C03 | Rolling Update | 更新 Deployment Image，觀察 Pod 逐步替換 | DONE |
| P5-C04 | Rolling Update | 確認 Rollout 成功與 API 新版回應 | DONE |
| P5-C05 | Rollback | 說明影響後執行回復，觀察 Deployment 與 API 恢復舊版 | DONE |
| P5-01 | Phase 5 結案 | Scaling、Self-healing、Rolling Update/Rollback 驗收完成 | DONE |

**完成條件：** 能觀察及說明三個實驗的結果，理解 Deployment 如何維持期望狀態、逐步更新及回復版本。

### Phase 6：Helm

**目標：** 理解 Helm Chart 與 Release，以 Chart 管理 Kubernetes 部署設定，理解 values.yaml 與版本操作。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P6-01 | 確認 Helm 與介紹 Helm Chart | 依實際環境確認 Helm；若未安裝，先說明、等待同意 | DONE |
| P6-02 | 建立簡單 Chart 與 values.yaml | 對應前面已完成的 API Deployment/Service；範圍保持簡單 | DONE |
| P6-03 | 規劃既有手動部署與 Helm Release 的共存或接替 | 不造成資源名稱衝突；如需清理、移除或變更，先取得同意 | DONE |
| P6-04 | 執行 helm install | Helm Release 安裝成功，API 可用 | DONE |
| P6-05 | 修改 values 並執行 helm upgrade | Release 更新成功，可辨識設定或版本差異 | DONE |
| P6-06 | 執行 helm rollback | 說明回復影響，Release 恢復上一個版本 | DONE |
| P6-07 | Phase 6 結案 | install、upgrade、rollback 均完成 | DONE |

**完成條件：** 理解 Chart、values.yaml、Release，並能操作 Helm install、upgrade、rollback。

### Phase 7：Azure AKS

**啟動門檻：** Phase 1 至 Phase 6 的本機實作均已由使用者確認完成，且使用者同意開始 Azure AKS 階段。此前不得建立任何 Azure 資源。

**目標：** 將 Products.Api、Orders.Api、Customers.Api 的相同應用程式部署到 Azure AKS。先解釋 AKS Cluster、Node Pool、ACR、Azure Networking、Kubernetes RBAC、Azure Identity，以及 Local Kubernetes 與 AKS 差異。

| ID | 步驟 | 驗收方式 | 狀態 |
|---|---|---|---|
| P7-01 | AKS 架構與 Local Kubernetes 差異 | 使用者理解各元件與責任範圍 | NOT STARTED |
| P7-02 | 規劃 Azure 資源、區域、權限及費用 | 使用當時官方資料估算 AKS、Node、ACR、Network 等成本，提出低成本練習方案 | NOT STARTED |
| P7-03 | 取得使用者明確費用與資源建立同意 | 未確認前不建立、不變更 Azure 資源或權限 | NOT STARTED |
| P7-04 | 建立或確認核准的 Azure Container Registry | 依使用者核准的規格執行 | NOT STARTED |
| P7-05 | Push 三套正式 API Images 到 ACR | 三套 Image 均可取得 | NOT STARTED |
| P7-06 | 建立核准的 AKS Cluster / Node Pool | Cluster 可用；網路、Identity、RBAC 依核准方式設定 | NOT STARTED |
| P7-07 | 連接 AKS 與 ACR | 驗證必要存取；涉及權限變更時先取得同意 | NOT STARTED |
| P7-08 | 部署三套正式 API | 逐套部署與驗收，不一次提供整批操作 | NOT STARTED |
| P7-09 | 驗證三套 API 在 AKS 運作 | 確認部署、Service、必要日誌與 API 回應 | NOT STARTED |
| P7-10 | 規劃停止或移除 Azure 實驗資源 | 先說明移除影響、可能仍有費用的資源，等待確認 | NOT STARTED |
| P7-11 | Phase 7 結案 | 三套 API 已成功部署且驗收；資源保留或清理狀態已記錄 | NOT STARTED |

**完成條件：** 相同三套 API 成功部署至 Azure AKS，能解釋其與 Local Kubernetes 的差異，並記錄實際建立資源及成本管理決策。

---

## 7. 實作紀錄（新紀錄追加於表格末端）

| 日期 | 步驟 ID | 結果 | 證據與決策概要 |
|---|---|---|---|
| 2026-12-29 | P1-01 | DONE | `dotnet new sln -n ContainerLearning -o C:\labs\ContainerLearning` 成功。 |
| 2026-12-29 | P4-01 | DONE | docker-desktop Cluster v1.36.4、desktop-control-plane Ready；local-k8s-study Namespace 已建立，Nginx Deployment、Pod 與 localhost:8080 port-forward 驗證成功。 |
| 2026-12-29 | PRE-API | DONE | 前置實驗 ContainerLearning.Api 正常建置、啟動；接著完成 Dockerfile、.dockerignore、Image 1.0.0 與 localhost:8080 容器測試。 |
| 2026-12-29 | PLAN-01 | DONE | 使用者提供正式原始需求。確定正式內容為 Products.Api、Orders.Api、Customers.Api，並依原訂 Phase 1–7 進行；保留前置實驗成果。 |
| 2026-12-29 | PLAN-02 | DONE | 建立此實作計畫與進度文件 v1.0；下一步 P1-02，尚未開始。 |
| 2026-12-29 | P1-02 | DONE | `dotnet new webapi -n Products.Api -o src/Products.Api -f net10.0 --use-controllers` 建立及還原成功；`dotnet sln add` 成功。Solution 列出原有 ContainerLearning.Api 與新增 Products.Api；csproj TargetFramework 為 net10.0，範本內含 Microsoft.AspNetCore.OpenApi 10.0.16。使用者要求後續精簡確認，不額外重複驗證。 |
| 2026-12-29 | P1 第 1 輪 | DONE | 使用者要求加速 Phase 1，合併 P1-03 至 P1-11 為兩輪。第 1 輪建立 Orders.Api、Customers.Api（net10.0 Controller-based），加入 Solution；批次建立 ProductsController、OrdersController、CustomersController，各含兩筆 In-Memory 資料、GET 列表與單筆、未找到回傳 404；原範本 WeatherForecast 及前置實驗保留。使用者回報三套 API 獨立 Release 建置成功，尚未驗收 HTTP endpoints。 |
| 2026-12-29 | P1 第 2 輪（P1-03、P1-04、P1-06、P1-07、P1-09、P1-10、P1-11） | DONE | 依教學使用 Release 既有建置，分別以 localhost:5001、5002、5003 啟動三套 API，驗收各自列表及既存 ID 回傳 200、不存在 ID 回傳 404。使用者回報「成功」，依精簡確認規則視為驗收通過；未取得完整 HTTP 輸出或個別 ID 紀錄，不要求重測。Phase 1 結案，下一步 P2-01。 |
| 2026-12-29 | PLAN-03 | DONE | 使用者希望將學習重點放在後續 Kubernetes 階段，並採 Git 版控及 Codex 協助撰寫 Dockerfile 等設定。提供 AGENTS.md 與 v1.4 完整計畫，新增協作分工及簡化 feature branch 流程；Phase 1 完成狀態不變，未開始 Phase 2。實際 Git 初始化與分支建立仍待使用者回報。 |
| 2026-12-29 | P2-01 | DONE | Codex 新增 src/Products.Api/Dockerfile，採 .NET 10 多階段建置；使用者確認檔案完成。 |
| 2026-12-29 | P2-02 | DONE | 使用者執行 docker build，以 Repository 根目錄為 Build Context，回報 products-api:1.0.0 建置成功。 |
| 2026-12-29 | P2-03 | DONE | 使用者啟動 products-api，Port Mapping 5001:8080，並回報 GET http://localhost:5001/api/products 驗收成功。 |
| 2026-12-29 | P2-04 | DONE | Codex 新增 src/Orders.Api/Dockerfile，沿用 Products 的精簡建置方式；使用者確認檔案完成。 |
| 2026-12-29 | P2-05 | DONE | 使用者執行 docker build，以 Repository 根目錄為 Build Context，回報 orders-api:1.0.0 建置成功。 |
| 2026-12-29 | P2-06 | DONE | 使用者啟動 orders-api，Port Mapping 5002:8080，並回報 GET http://localhost:5002/api/orders 驗收成功。 |
| 2026-12-29 | P2-07 | DONE | Codex 新增 src/Customers.Api/Dockerfile，沿用 Products、Orders 的精簡建置方式；使用者確認檔案完成。 |
| 2026-12-29 | P2-08 | DONE | 使用者執行 docker build，以 Repository 根目錄為 Build Context，回報 customers-api:1.0.0 建置成功。 |
| 2026-12-29 | P2-09 | DONE | 使用者啟動 customers-api，Port Mapping 5003:8080，並回報 GET http://localhost:5003/api/customers 驗收成功。 |
| 2026-12-29 | P2-10 | DONE | 使用者回報三套正式 Image 的 Tag 均為 1.0.0、Container 均為 Up、Port Mapping 正確，指定先保留資源。未停止或移除資源；依使用者回報完成 Phase 2 驗收，不要求重測。 |
| 2026-12-29 | PLAN-04 | DONE | 依使用者要求更新完整計畫為 v1.5，記錄 Phase 2 完成及正式容器設定，接續點設為 P3-01（READY），暫不開始 Compose 實作。保留原始需求、步驟與歷史紀錄。 |
| 2026-12-29 | P3-01 | DONE | Codex 於 feature/docker-compose 新增根目錄 compose.yaml，宣告三套 API services，沿用已驗收的 Image 1.0.0、各自 Dockerfile、根目錄 Build Context 與 5001/5002/5003 → 8080 Port Mapping；使用者回報 docker compose config 執行成功。 |
| 2026-12-29 | P3-02 | DONE | 說明既有容器占用 Port，提供停止原容器並保留資源、使用 docker compose up -d --no-build --pull never 啟動的指令；使用者回報三套服務均為 Up。未由 Codex 執行 Docker 操作，未要求重新建置 Images。 |
| 2026-12-29 | P3-03 | DONE | 使用者以 PowerShell 驗收 localhost:5001/api/products、localhost:5002/api/orders、localhost:5003/api/customers，回報三個端點皆回傳 200，JSON 資料正常。依回報驗收，不要求額外測試。 |
| 2026-12-29 | P3-04 | DONE | 提供 docker compose stop、ps -a、start、ps；使用者回報停止及重新啟動皆成功，三套服務均恢復 Up。操作保留容器與 Images；未另行取得重新啟動後的 HTTP 驗收結果。 |
| 2026-12-29 | P3-05 | DONE | 使用者要求 Phase 3 結案並保留現有容器與 Images；依 P3-01 至 P3-04 的驗收回報確認三套服務由 Compose 管理，完成 Phase 3。無需重測或清理資源。 |
| 2026-12-29 | PLAN-05 | DONE | 依使用者要求更新完整計畫為 v1.6，保留原始需求與歷史紀錄，記錄 Phase 3 全部 DONE、資源保留及 feature/docker-compose 分支；接續點設為 P4-02（READY），P4-01 沿用前置驗證，不提前開始 Phase 4，不執行 Git 提交、合併或推送。 |
| 2026-12-29 | P4-02 | DONE | 使用者確認 products-api:1.0.0、orders-api:1.0.0、customers-api:1.0.0 均已匯入 desktop-control-plane 的 containerd Image Store；後續 Deployment 使用 imagePullPolicy: Never，不重做已驗收環境檢查。 |
| 2026-12-29 | P4-03 | DONE | Codex 新增 k8s/products-deployment.yaml；使用者自行部署並回報 Products Pod READY 1/1、STATUS Running。 |
| 2026-12-29 | P4-04 | DONE | Codex 新增 k8s/products-service.yaml，採 ClusterIP、Port 80 → 8080；使用者自行部署，以 port-forward 18081:80 驗證 /api/products，回報 HTTP 200、Products JSON 正常。 |
| 2026-12-29 | P4-05 | DONE | Codex 新增 k8s/orders-deployment.yaml；使用者自行部署並回報 Orders Pod READY 1/1、STATUS Running。 |
| 2026-12-29 | P4-06 | DONE | Codex 新增 k8s/orders-service.yaml，採 ClusterIP、Port 80 → 8080；使用者自行部署，以 port-forward 18082:80 驗證 /api/orders，回報 HTTP 200、Orders JSON 正常。 |
| 2026-12-29 | P4-07 | DONE | Codex 新增 k8s/customers-deployment.yaml；使用者自行部署並回報 Customers Pod READY 1/1、STATUS Running。 |
| 2026-12-29 | P4-08 | DONE | Codex 新增 k8s/customers-service.yaml，採 ClusterIP、Port 80 → 8080；使用者自行部署，以 port-forward 18083:80 驗證 /api/customers，回報 HTTP 200、Customers JSON 正常。 |
| 2026-12-29 | P4-09 | DONE | 依使用者既有驗收回報確認三套 Deployment 的 Pods Ready、三套 API 可透過各自 Service 配合 port-forward 存取，完成 Phase 4。保留現有 Kubernetes 資源、容器、Images 與前置實驗資源，不要求重測或清理。 |
| 2026-12-29 | PLAN-06 | DONE | 依使用者要求更新完整計畫為 v1.7，記錄 P4-02 至 P4-09 全部 DONE、Phase 4 結案及資源保留；接續點設為 P5-A01（READY），暫不開始 Phase 5。保留原始需求與歷史紀錄，未執行部署、Scaling、Git 或 Azure 操作。 |
| 2026-12-29 | P5-A01、P5-A02 | DONE | 使用者於本次對話開始時確認 Scaling 兩步均已驗收：Products 從 1 Replica 擴充至 3，完成 Pods、Ready/Desired Replicas 觀察。未取得當時完整輸出，依回報記錄，不重做。 |
| 2026-12-29 | P5-B01、P5-B02 | DONE | 使用者於本次對話開始時確認 Self-healing 兩步均已驗收，包含影響說明與同意、刪除 Pod 後由 Kubernetes 建立替代 Pod 並恢復期望副本數。未取得個別 Pod 名稱或完整輸出，不補造細節。 |
| 2026-12-29 | P5-C01 | DONE | Codex 僅修改 ProductsController 的兩個 GET actions，新增 X-App-Version: 1.1.0，保留 Endpoint、Response Model、測試資料與狀態碼邏輯；維持 .NET 10、未新增套件或測試專案。Release Build 在此次程序停用 telemetry 以避開 Registry 存取限制後成功，0 警告、0 錯誤；使用者確認驗收完成。 |
| 2026-12-29 | P5-C02 | DONE | 使用者自行建置 products-api:1.1.0、docker save 匯出並複製至 Node。/tmp 路徑出現檔案不存在，改用 /var/tmp 後確認成功匯入，能列出 docker.io/library/products-api:1.1.0；沿用 containerd k8s.io Image Store，未更新 Deployment。 |
| 2026-12-29 | P5-C03 | DONE | 使用者執行 set image 更新 Products Deployment 至 1.1.0 並監看；截圖顯示新 Pods 逐步 Running、舊 Pods 逐步終止，Deployment 最終 READY 3/3、UP-TO-DATE 3、AVAILABLE 3。保持 3 Replicas，未重新 apply 原本 replicas: 1 的 YAML。 |
| 2026-12-29 | P5-C04 | DONE | 使用者回報 Rollout 成功，經 Products Service port-forward 驗證 /api/products 與 /api/products/1 皆 HTTP 200，X-App-Version 均為 1.1.0，明確確認驗收完成。 |
| 2026-12-29 | P5-C05 | DONE | 說明 Rollback 影響後，由使用者回復至 1.0.0。截圖顯示 Rollout 成功、三個 Products Pods 使用 products-api:1.0.0 且 Running；兩個 GET endpoints 均 HTTP 200，X-App-Version 不存在。維持叢集 3 Replicas，本機程式碼保留 1.1.0 修改，不假設 revision 編號。 |
| 2026-12-29 | P5-01 | DONE | 依 Scaling、Self-healing、Rolling Update 與 Rollback 的既有使用者驗收結果確認 Phase 5 結案；保留現有資源，不重做部署、Build 或環境檢查，不執行額外停止、刪除或清理。 |
| 2026-12-29 | PLAN-07 | DONE | 依使用者要求先對齊 Phase 5 全部步驟、總覽與接續點，再更新為 v1.8；新增實驗證據、Rollback 後狀態與原始碼/YAML/叢集差異紀錄，保留原始需求與歷史紀錄。接續點為 P6-01（READY），Phase 6 尚未開始，未執行 Helm、Git 或 Azure 操作。 |

| 2026-12-29 | P6-01 | DONE | 使用者確認 P6-01 已完成驗收，Windows 已成功安裝 Helm v4.3.3；不重做環境檢查或安裝。 |
| 2026-12-29 | P6-02 | DONE | Codex 新增 helm/products-api/ 下四個 Chart 檔案，使用 v2 application Chart、Version 0.1.0、appVersion 1.0.0；初始 replicaCount: 1，沿用 products-api:1.0.0、Never、8080、ClusterIP Port 80；使用者確認檔案。 |
| 2026-12-29 | P6-03 | DONE | 使用者確認共存規劃：Release products-helm 對應 Deployment/Service products-helm-products-api，以 app.kubernetes.io/name 與 app.kubernetes.io/instance 對應新 Pods，不使用既有 app: products-api；保留既有手動部署，不接管或移除資源。 |
| 2026-12-29 | P6-04 | DONE | 使用者自行安裝 products-helm 至 local-k8s-study，回報 deployed、Deployment Rollout 成功，透過新 Service 的 18084:80 port-forward 驗收 /api/products 回傳 HTTP 200 與正常 JSON。 |
| 2026-12-29 | P6-05 | DONE | Codex 僅將 values.yaml 的 replicaCount 改為 2；使用者執行 helm upgrade，回報 deployed、Rollout 成功、READY 2/2，Image 維持 1.0.0。 |
| 2026-12-29 | P6-06 | DONE | 已說明副本數 2 → 1、控制器終止多出 Pod、保留手動部署及本機 values 不變的影響，提供回復上一個 revision 的指令；使用者回報 helm rollback 成功、Rollout 成功、READY 1/1。未取得 revision 編號或 Rollback 後 API 驗收，不補造。 |
| 2026-12-29 | P6-07 | DONE | 依使用者逐步驗收回報完成 Phase 6 結案，保留 Helm Release 與既有資源；記錄叢集 1 Replica、本機 values.yaml 仍為 2 的差異，不重做操作或清理，暫不開始 Phase 7。 |
| 2026-12-29 | PLAN-08 | DONE | 依使用者要求更新完整計畫為 v1.9，對齊 Phase 6 步驟、總覽、環境與接續點，新增第 5.7 節及驗收紀錄；保留原始規格與歷史證據。下一步 P7-01 尚未開始，等待明確要求；未執行 Helm、Docker、kubectl、Git 或 Azure 操作。 |

### 問題紀錄

目前沒有已知的未解決建置或執行錯誤。遇到問題時，追加以下格式並保留最後一次成功的接續點：

```text
日期：
步驟 ID：
狀態：BLOCKED / RESOLVED
問題與實際錯誤：
已嘗試的處理：
解決方式（確認後填寫）：
下一個行動：
```

## 8. 文件更新與新對話接續方式

### 8.1 每次實作完成後

1. 使用者回報成功、輸出或截圖。
2. 導師根據實際證據將對應步驟更新為 DONE，若失敗則為 BLOCKED，不能猜測成功。
3. 更新「目前階段」、「最後已完成」、「下一個待執行」、「目前問題」和「Phase 總覽」，在第 7 節追加實作紀錄。
4. 更新文件版本及日期；保留其他未變更需求、步驟 ID 和既有紀錄。
5. 提供完整的更新版 ImplementationPlan.md；使用者再將檔案上傳至 ChatGPT 專案，並同步至 Repository 根目錄，取代舊版本或確保兩處只使用同一最新版本。
6. 更新文件不代表自動開始下一步，必須等待使用者提出繼續要求。

不應將每個對話生成多份互相衝突的進度檔。若專案仍有舊檔，依最新版本與日期辨識；遇到矛盾應詢問使用者，不擅自合併狀態。

### 8.2 每次新開對話

建議使用以下提示詞：

```text
請先完整讀取本專案的最新版 ImplementationPlan.md。

依照「目前接續點」與「教學與安全規範」繼續 Local_K8s_Study。
請先確認目前 Phase、最後完成的步驟、下一個步驟；
不要重做已完成的環境檢查或修改既定需求。

本次只提供下一個待執行步驟，等待我回報。
實作完成並確認成功後，請更新同一份實作計畫 md 檔，
提供完整的更新版供我放回 ChatGPT 專案。
```

若對話中提供新證據與文件紀錄不一致，先確認該差異，再修正進度。不因新對話而假設所有先前操作需要重做。
