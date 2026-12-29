# AGENTS.md — ContainerLearning / Local_K8s_Study

## 1. Purpose

這是個人的 Kubernetes 與 Azure AKS 學習專案，不是商業系統。
Codex 負責必要的程式碼、Dockerfile、YAML、Helm Chart 與設定檔實作；
ChatGPT 負責教學、規劃、驗收及進度紀錄；使用者負責實際執行部署與觀察結果。

學習重心為 Phase 4–7，特別是 Kubernetes 的 Deployment、Service、Scaling、
Self-healing、Rolling Update、Rollback、Helm，以及 Azure AKS。
Phase 2–3 以精簡實作與必要驗收建立容器化基礎，不加入非必要擴充。

## 2. Source of truth

- 開始任何工作前，完整讀取 Repository 根目錄的 `ImplementationPlan.md`，確認版本、目前 Phase、接續點、已完成步驟與驗收條件。
- 依使用者本次指定的步驟 ID 執行；未指定時使用文件的下一個待執行步驟。
- 不重做歷史上已驗收的工作，不擅自跳到後續步驟或改變原始規格。
- 如使用者指示與計畫存在矛盾，先說明差異，不自行覆寫計畫或假設成功。
- 設定檔寫好不代表部署成功。不得自行將步驟標為 DONE；由使用者驗收後，ChatGPT 更新完整計畫，使用者同步 Repository 與 ChatGPT 專案版本。

## 3. Technical constraints

- Windows 11、PowerShell、.NET 10、ASP.NET Core Web API（Controller-based）。
- 沿用既有 Solution（不更名或轉換格式），不升級 .NET，不新增額外套件或框架。
- 三套正式 API 已完成 Phase 1 並驗收；除明確指定的版本更新實驗或必要錯誤修正外，不修改其 Controllers、資料、API 路由或業務邏輯。

| Project | Endpoint prefix | Local Docker/Compose port |
|---|---|---:|
| `src/Products.Api` | `/api/products` | 5001 |
| `src/Orders.Api` | `/api/orders` | 5002 |
| `src/Customers.Api` | `/api/customers` | 5003 |

- 容器化規劃預設：官方 .NET 10 SDK / ASP.NET Runtime Images、多階段建置、Linux Container、HTTP 8080、初始 Image Tag `1.0.0`。實際設定須與既有環境、已確認命名及計畫一致。
- 各正式服務使用獨立 Dockerfile；後續 Compose、Kubernetes 與 Helm 沿用已驗收的 Image 名稱、Tag、Port 和 Build Context。不要擅自使用 `latest`、更換 Image 名稱或加入服務互相呼叫。
- 本機 Kubernetes 使用既有 Docker Desktop Cluster、Context `docker-desktop`、Namespace `local-k8s-study`。
- 保留前置實驗 `src/ContainerLearning.Api`、根目錄 Dockerfile、既有 .dockerignore 與實驗資源；任何移除、重整或變更先說明必要性並取得同意。
- 不加入 Database、Redis、Vue、JWT、Gateway、Ingress、Persistent Volume、額外監控、CI/CD、複雜分層等計畫未要求的功能。

## 4. How to implement

1. 只檢查當前任務相關目錄、必要檔案及 Git 狀態；保留使用者未提交的變更。
2. 優先使用簡單、可讀、可維護的實作，而非引入通用框架或過度抽象。
3. Phase 2–3：Codex 可依當前步驟建立 Dockerfile、compose.yaml 等檔案，並提供必要的 PowerShell 操作指令。未獲明確要求時，不提前建立後續服務設定或跳過計畫中的驗收。
4. Phase 4–7：可以協助撰寫當前步驟需要的 manifests、Chart 或相關必要設定；對 Deployment、Service、labels/selectors、replicas、image、ports、更新策略等與當前步驟相關的欄位，簡短說明用途。不得代替使用者操作實驗或預先實作全部 Phase。
5. 使用者明確要求時可以執行必要的非破壞性驗證；預設不重複編譯、測試或環境檢查，不新增測試專案或驗證腳本。
6. 交付時回報：步驟 ID、變更的檔案、關鍵設計、使用者需要執行的指令、預期結果，以及尚未實際驗證的項目。不要虛構成功結果。

## 5. Safety and permissions

- 預設 Docker build/run、Compose 啟停、kubectl apply/scale/rollout、Helm install/upgrade/rollback 與 Azure 操作由使用者執行，以保留學習過程。
- 不自行執行會刪除容器、Image、Volume、Kubernetes 資源、原始碼、Git 歷史的指令；不執行 prune、reset --hard、clean -fd、force push。涉及刪除或重大設定／權限變更時，先說明影響並取得同意。
- 不切換 Kubernetes Context、不擅自安裝 kind、Minikube、Helm 或其他工具。
- 未進入 Phase 7 並取得使用者明確費用與資源建立同意前，不建立 Azure 資源、調整權限或執行造成費用的操作。
- 不使用或提交公司程式碼、企業憑證、Token、密碼、私鑰、機密設定、真實個資、.env 或 kubeconfig。只使用本機自建範例；若需要敏感參數，使用 placeholder。

## 6. Git workflow

使用簡化 feature branch 流程，不導入完整 GitFlow 或 develop 分支。

| Branch | Scope |
|---|---|
| `main` | 使用者已驗收的穩定版本 |
| `feature/docker` | Phase 2 |
| `feature/docker-compose` | Phase 3 |
| `feature/kubernetes` | Phase 4–5 |
| `feature/helm` | Phase 6 |
| `feature/aks` | Phase 7 |

- 目前規劃由 Phase 1 Baseline 建立 `feature/docker`，完成驗收後再由使用者提交並合併回 main。
- 不自行建立、切換、刪除分支，亦不得自行 stage、commit、merge、push；除非使用者明確要求當次操作。
- 建議提交訊息使用 `feat:`、`fix:`、`docs:`、`chore:` 等前綴；依一個可驗收的變更範圍提交。
- 不加入 IDE/build outputs（如 .vs、bin、obj）、憑證或臨時檔案。若現有 .gitignore 需要調整，保留原有規則，只做必要補充。

## 7. Communication

繁體中文回覆，保留技術名詞與指令的英文名稱。
以必要操作為主，避免過多確認、重複說明、額外驗證與提前設計。
遇到實際阻礙時，回報錯誤、原因、最小修正及尚未完成的驗收。
