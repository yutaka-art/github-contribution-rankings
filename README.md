English version is below.

# GitHub Contribution Rankings

![License](https://img.shields.io/github/license/yutaka-art/github-contribution-rankings)
![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Blazor](https://img.shields.io/badge/Blazor-Server-blueviolet)
![Azure](https://img.shields.io/badge/Azure-App%20Service-blue)

GitHub Organizationメンバーの貢献度を可視化し、ランキング表示するモダンなWebアプリケーションです。GitHub GraphQL APIを活用してリアルタイムでメンバーのコントリビューション情報を収集・分析し、直感的なダッシュボードとして提供します。

![image.png](images/001.png)

![image.png](images/002.png)


## 🚀 主な機能

### 📊 貢献度可視化
- **コミット数ランキング** - メンバー別のコミット貢献度
- **プルリクエストランキング** - PR作成数による貢献度評価
- **レビューランキング** - コードレビュー参加度
- **総合ランキング** - 全ての貢献活動を統合した総合評価

### 📈 リアルタイム統計
- 組織全体の統計情報（総コミット数、総PR数、総レビュー数）
- アクティブメンバー数の追跡
- トップコントリビューターの表示

### 🎨 インタラクティブチャート
- **バーチャート** - メンバー間の貢献度比較
- **円グラフ** - 貢献種別の分布表示
- Chart.js を使用した美しい可視化

### ⚡ 高性能データ処理
- **バッチ処理** - 大量メンバーデータの効率的な取得
- **並列処理** - GraphQLクエリの最適化
- **レート制限対応** - GitHub API制限への自動対応
- **キャッシュ機能** - アプリケーションレベルでのデータキャッシュ

## 🏗️ アーキテクチャ

```mermaid
graph TB
    %% クライアント
    subgraph "Client"
        BROWSER[Web Browser<br/>/rankings ページ<br/>Razor Components UI]
    end

    %% アプリケーション（コンテナ前提）
    subgraph "App Container (.NET 8 / ASP.NET Core)"
        APP[ASP.NET Core<br/>Razor Components App]
        SERVICE[GitHubOrganizationService<br/>・Orgメンバー取得<br/>・Contributions集計<br/>・ランキング作成]
        CACHE[(In-memory Cache<br/>OrganizationData)]
        AI[Application Insights<br/>ログ / テレメトリ]
    end

    %% ホスティング環境（例）
    subgraph "Hosting (Azure / other cloud)"
        PaaS[Azure App Service /<br/>Azure Container Apps / AKS<br/>※コンテナ実行基盤]
    end

    %% GitHub 側
    subgraph "GitHub"
        GQL[GitHub GraphQL API v4<br/>・Organization<br/>・ContributionsCollection]
    end

    %% 矢印
    BROWSER -->|HTTPS| APP
    APP --> SERVICE
    SERVICE --> CACHE
    SERVICE -->|GraphQL over HTTPS| GQL
    APP -->|Telemetry| AI
    APP -.runs on.-> PaaS

    %% 見た目用クラス
    classDef client fill:#e1f5fe,stroke:#90caf9;
    classDef app fill:#e8f5e9,stroke:#a5d6a7;
    classDef hosting fill:#fffde7,stroke:#fff59d;
    classDef github fill:#f3e5f5,stroke:#ce93d8;
    classDef infra fill:#fafafa,stroke:#e0e0e0;

    class BROWSER client
    class APP,SERVICE,CACHE,AI app
    class PaaS hosting
    class GQL github
```

```
GitHubEnhanceWeb/
├── src/GitHubEnhanceWeb/
│   ├── Components/                    # Blazor UI Components
│   │   ├── Pages/
│   │   │   ├── Home.razor            # ホームページ
│   │   │   └── Rankings.razor        # メインランキングページ
│   │   └── Shared/
│   │       ├── Charts/               # チャート表示コンポーネント
│   │       ├── Rankings/             # ランキング表示コンポーネント
│   │       └── Statistics/           # 統計情報コンポーネント
│   ├── Models/                       # データモデル
│   │   ├── OrganizationData.cs       # 組織データ構造
│   │   ├── OrgResponse.cs            # GraphQL レスポンス
│   │   └── UserContributionsResponse.cs
│   ├── Services/                     # ビジネスロジック
│   │   ├── GitHubOrganizationService.cs   # GitHub API統合
│   │   ├── MockDataService.cs             # テスト用モック
│   │   └── SettingsProvider.cs            # 環境設定管理
│   └── wwwroot/                      # 静的リソース
├── deploy/appservice/
│   └── main.bicep                    # Azure Infrastructure as Code
└── .github/workflows/
    └── deploy-to-fronend-enhanceweb.yml    # CI/CD Pipeline
```

## 🛠️ 技術スタック

| 技術領域 | 使用技術 |
|---------|---------|
| **フロントエンド** | Blazor Server, Bootstrap 5, Chart.js |
| **バックエンド** | ASP.NET Core 8.0, C# |
| **API統合** | GraphQL (GitHub GraphQL API v4) |
| **データ処理** | 並列処理, バッチ処理, メモリキャッシュ |
| **監視・ログ** | Application Insights, 構造化ログ |
| **インフラ** | Azure App Service, Docker |
| **CI/CD** | GitHub Actions, GitHub Container Registry |
| **IaC** | Bicep Templates |

## 📋 前提条件

- **.NET 8.0 SDK** またはそれ以降
- **GitHub Personal Access Token** (組織アクセス権限付き)
- **Docker** (コンテナ実行の場合)
- **Azure アカウント** (クラウドデプロイの場合)

## ⚙️ セットアップ

### 1. リポジトリのクローン

```bash
git clone https://github.com/yutaka-art/github-contribution-rankings-dev.git
cd github-contribution-rankings-dev/GitHubEnhanceWeb
```

### 2. 環境変数の設定

以下の環境変数を設定してください：

```bash
# GitHub API設定
export APIURL="https://api.github.com/graphql"
export PAT="your_github_personal_access_token"
export ORGANIZATION="your_organization_name"

# オプション: モックモード（開発用）
export MOCK_MODE="0"  # 0=実際のAPI, 1=モックデータ
```

### 3. 依存関係のインストール

```bash
cd src
dotnet restore
```

### 4. アプリケーションの実行

#### ローカル開発環境
```bash
dotnet run --project GitHubEnhanceWeb
```

#### Docker コンテナ
```bash
docker build -t github-contribution-rankings .
docker run -p 5000:80 \
  -e APIURL="https://api.github.com/graphql" \
  -e PAT="your_token" \
  -e ORGANIZATION="your_org" \
  github-contribution-rankings
```

アプリケーションは `https://localhost:5001` または `http://localhost:5000` で利用できます。

## 🔧 設定オプション

### appsettings.json

```json
{
  "GitHubApi": {
    "MaxRetries": 3,        // API失敗時の最大リトライ回数
    "MaxPages": 100,        // 取得する最大ページ数（5000メンバーまで対応）
    "RetryDelayMs": 1000    // リトライ間隔（ミリ秒）
  },
  "Logging": {
    "LogLevel": {
      "GitHubEnhanceWeb.Services.GitHubOrganizationService": "Information"
    }
  }
}
```

### 環境変数

| 変数名 | 説明 | 必須 | デフォルト値 |
|--------|------|------|-------------|
| `APIURL` | GitHub GraphQL API エンドポイント | ✅ | - |
| `PAT` | GitHub Personal Access Token | ✅ | - |
| `ORGANIZATION` | 対象組織名 | ✅ | - |
| `MOCK_MODE` | モックモード (0: 無効, 1: 有効) | ❌ | 0 |

## 🚀 Azure デプロイ

### 1. Bicep テンプレートによるリソース作成

```bash
az deployment group create \
  --resource-group your-resource-group \
  --template-file deploy/appservice/main.bicep \
  --parameters \
    envFullName="prod-gh-rankings" \
    gitHubUserName="your-username" \
    gitHubContainerRegistryPassword="your-token" \
    gitHubGetDataPat="your-api-token" \
    gitHubOrganizationName="your-organization" \
    mockMode="mock-mode 0 or 1"
```

### 2. GitHub Actions による自動デプロイ

`.github/workflows/deploy-to-fronend-enhanceweb.yml` により、`main` ブランチへのプッシュで自動デプロイされます。

必要なGitHub Secrets:
- `AZURE_CREDENTIALS`
- GitHub Container Registry は自動設定

## 📊 パフォーマンス特性

- **大規模組織対応**: 5,000+ メンバーまで対応
- **効率的データ取得**: バッチサイズ5でのGraphQLクエリ最適化
- **レート制限対策**: API呼び出し間隔の自動調整
- **メモリ効率**: アプリケーションレベルでのインメモリキャッシュ

## 🤝 コントリビューション

1. このリポジトリをフォーク
2. フィーチャーブランチを作成 (`git checkout -b feature/AmazingFeature`)
3. 変更をコミット (`git commit -m 'Add some AmazingFeature'`)
4. ブランチにプッシュ (`git push origin feature/AmazingFeature`)
5. Pull Request を作成

## 📄 ライセンス

このプロジェクトは [LICENSE](LICENSE) ファイルに記載されたライセンスの下で配布されています。

## 🙋‍♀️ サポート

- **Issues**: [GitHub Issues](https://github.com/yutaka-art/github-contribution-rankings-dev/issues)
- **Documentation**: [Wiki](https://github.com/yutaka-art/github-contribution-rankings-dev/wiki)

---

⭐ このプロジェクトが役に立った場合は、Star をお願いします！

---

# GitHub Contribution Rankings

![License](https://img.shields.io/github/license/yutaka-art/github-contribution-rankings)
![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Blazor](https://img.shields.io/badge/Blazor-Server-blueviolet)
![Azure](https://img.shields.io/badge/Azure-App%20Service-blue)

A modern web application that visualizes and ranks GitHub Organization members' contributions. It collects and analyzes member contribution information in real-time using GitHub GraphQL API, providing an intuitive dashboard.

![image.png](images/001.png)

![image.png](images/002.png)

## 🚀 Key Features

### 📊 Contribution Visualization
- **Commit Rankings** - Member contribution rankings by commits
- **Pull Request Rankings** - Contribution evaluation by PR creation count
- **Review Rankings** - Code review participation levels
- **Overall Rankings** - Comprehensive evaluation integrating all contribution activities

### 📈 Real-time Statistics
- Organization-wide statistics (total commits, total PRs, total reviews)
- Active member count tracking
- Top contributor display

### 🎨 Interactive Charts
- **Bar Charts** - Contribution comparison between members
- **Pie Charts** - Distribution display by contribution type
- Beautiful visualization using Chart.js

### ⚡ High-performance Data Processing
- **Batch Processing** - Efficient retrieval of large member datasets
- **Parallel Processing** - GraphQL query optimization
- **Rate Limit Handling** - Automatic response to GitHub API limitations
- **Caching Feature** - Application-level data caching

## 🏗️ Architecture

```mermaid
graph TB
    %% Client
    subgraph "Client"
        BROWSER[Web Browser<br/>/rankings page<br/>Razor Components UI]
    end

    %% Application (Container-based)
    subgraph "App Container (.NET 8 / ASP.NET Core)"
        APP[ASP.NET Core<br/>Razor Components App]
        SERVICE[GitHubOrganizationService<br/>・Org member retrieval<br/>・Contributions aggregation<br/>・Rankings creation]
        CACHE[(In-memory Cache<br/>OrganizationData)]
        AI[Application Insights<br/>Logs / Telemetry]
    end

    %% Hosting Environment (Example)
    subgraph "Hosting (Azure / other cloud)"
        PaaS[Azure App Service /<br/>Azure Container Apps / AKS<br/>※Container execution platform]
    end

    %% GitHub Side
    subgraph "GitHub"
        GQL[GitHub GraphQL API v4<br/>・Organization<br/>・ContributionsCollection]
    end

    %% Arrows
    BROWSER -->|HTTPS| APP
    APP --> SERVICE
    SERVICE --> CACHE
    SERVICE -->|GraphQL over HTTPS| GQL
    APP -->|Telemetry| AI
    APP -.runs on.-> PaaS

    %% Styling classes
    classDef client fill:#e1f5fe,stroke:#90caf9;
    classDef app fill:#e8f5e9,stroke:#a5d6a7;
    classDef hosting fill:#fffde7,stroke:#fff59d;
    classDef github fill:#f3e5f5,stroke:#ce93d8;
    classDef infra fill:#fafafa,stroke:#e0e0e0;

    class BROWSER client
    class APP,SERVICE,CACHE,AI app
    class PaaS hosting
    class GQL github
```

```
GitHubEnhanceWeb/
├── src/GitHubEnhanceWeb/
│   ├── Components/                    # Blazor UI Components
│   │   ├── Pages/
│   │   │   ├── Home.razor            # Home Page
│   │   │   └── Rankings.razor        # Main Rankings Page
│   │   └── Shared/
│   │       ├── Charts/               # Chart Display Components
│   │       ├── Rankings/             # Ranking Display Components
│   │       └── Statistics/           # Statistics Components
│   ├── Models/                       # Data Models
│   │   ├── OrganizationData.cs       # Organization Data Structure
│   │   ├── OrgResponse.cs            # GraphQL Response
│   │   └── UserContributionsResponse.cs
│   ├── Services/                     # Business Logic
│   │   ├── GitHubOrganizationService.cs   # GitHub API Integration
│   │   ├── MockDataService.cs             # Mock for Testing
│   │   └── SettingsProvider.cs            # Environment Configuration
│   └── wwwroot/                      # Static Resources
├── deploy/appservice/
│   └── main.bicep                    # Azure Infrastructure as Code
└── .github/workflows/
    └── deploy-to-fronend-enhanceweb.yml    # CI/CD Pipeline
```

## 🛠️ Technology Stack

| Technology Domain | Technologies Used |
|------------------|------------------|
| **Frontend** | Blazor Server, Bootstrap 5, Chart.js |
| **Backend** | ASP.NET Core 8.0, C# |
| **API Integration** | GraphQL (GitHub GraphQL API v4) |
| **Data Processing** | Parallel Processing, Batch Processing, Memory Cache |
| **Monitoring & Logging** | Application Insights, Structured Logging |
| **Infrastructure** | Azure App Service, Docker |
| **CI/CD** | GitHub Actions, GitHub Container Registry |
| **IaC** | Bicep Templates |

## 📋 Prerequisites

- **.NET 8.0 SDK** or later
- **GitHub Personal Access Token** (with organization access permissions)
- **Docker** (for container execution)
- **Azure Account** (for cloud deployment)

## ⚙️ Setup

### 1. Clone Repository

```bash
git clone https://github.com/yutaka-art/github-contribution-rankings-dev.git
cd github-contribution-rankings-dev/GitHubEnhanceWeb
```

### 2. Environment Variables Setup

Configure the following environment variables:

```bash
# GitHub API Configuration
export APIURL="https://api.github.com/graphql"
export PAT="your_github_personal_access_token"
export ORGANIZATION="your_organization_name"

# Optional: Mock Mode (for development)
export MOCK_MODE="0"  # 0=Actual API, 1=Mock Data
```

### 3. Install Dependencies

```bash
cd src
dotnet restore
```

### 4. Run Application

#### Local Development Environment
```bash
dotnet run --project GitHubEnhanceWeb
```

#### Docker Container
```bash
docker build -t github-contribution-rankings .
docker run -p 5000:80 \
  -e APIURL="https://api.github.com/graphql" \
  -e PAT="your_token" \
  -e ORGANIZATION="your_org" \
  github-contribution-rankings
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## 🔧 Configuration Options

### appsettings.json

```json
{
  "GitHubApi": {
    "MaxRetries": 3,        // Maximum retry count on API failure
    "MaxPages": 100,        // Maximum pages to fetch (supports up to 5000 members)
    "RetryDelayMs": 1000    // Retry interval (milliseconds)
  },
  "Logging": {
    "LogLevel": {
      "GitHubEnhanceWeb.Services.GitHubOrganizationService": "Information"
    }
  }
}
```

### Environment Variables

| Variable | Description | Required | Default Value |
|----------|------------|----------|---------------|
| `APIURL` | GitHub GraphQL API Endpoint | ✅ | - |
| `PAT` | GitHub Personal Access Token | ✅ | - |
| `ORGANIZATION` | Target Organization Name | ✅ | - |
| `MOCK_MODE` | Mock Mode (0: Disabled, 1: Enabled) | ❌ | 0 |

## 🚀 Azure Deployment

### 1. Resource Creation with Bicep Templates

```bash
az deployment group create \
  --resource-group your-resource-group \
  --template-file deploy/appservice/main.bicep \
  --parameters \
    envFullName="prod-gh-rankings" \
    gitHubUserName="your-username" \
    gitHubContainerRegistryPassword="your-token" \
    gitHubGetDataPat="your-api-token" \
    gitHubOrganizationName="your-organization" \
    mockMode="mock-mode 0 or 1"
```

### 2. Automated Deployment with GitHub Actions

Automatic deployment occurs on pushes to the `main` branch via `.github/workflows/deploy-to-fronend-enhanceweb.yml`.

Required GitHub Secrets:
- `AZURE_CREDENTIALS`
- GitHub Container Registry is automatically configured

## 📊 Performance Characteristics

- **Large Organization Support**: Supports 5,000+ members
- **Efficient Data Retrieval**: GraphQL query optimization with batch size of 5
- **Rate Limit Mitigation**: Automatic adjustment of API call intervals
- **Memory Efficiency**: Application-level in-memory caching

## 🤝 Contributing

1. Fork this repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Create a Pull Request

## 📄 License

This project is distributed under the license described in the [LICENSE](LICENSE) file.

## 🙋‍♀️ Support

- **Issues**: [GitHub Issues](https://github.com/yutaka-art/github-contribution-rankings-dev/issues)
- **Documentation**: [Wiki](https://github.com/yutaka-art/github-contribution-rankings-dev/wiki)

---

⭐ If this project was helpful, please consider giving it a Star!