using GitHubEnhanceWeb.Components.Shared.Rankings;
using GitHubEnhanceWeb.Models;
using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace GitHubEnhanceWeb.Services
{
    public interface IGitHubOrganizationService
    {
        Task<OrganizationData> GetOrganizationDataAsync(string organizationLogin, IProgress<LoadingProgress>? progress = null);
        Task<OrganizationData> RefreshOrganizationDataAsync(string organizationLogin, IProgress<LoadingProgress>? progress = null);
        OrganizationData? GetCachedOrganizationData();
        bool IsDataLoaded { get; }
        DateTime? LastRefreshTime { get; }
    }

    public class GitHubOrganizationService : IGitHubOrganizationService
    {
        private readonly ILogger<GitHubOrganizationService> _logger;
        private readonly GitHubApiOptions _options;
        private readonly IMockDataService _mockDataService;
        private readonly SemaphoreSlim _dataLoadSemaphore = new(1, 1);
        
        // アプリケーション全体で共有されるキャッシュデータ
        private static OrganizationData? _cachedData;
        private static bool _isDataLoaded = false;

        public bool IsDataLoaded => _isDataLoaded;
        public DateTime? LastRefreshTime => _cachedData?.RefreshTime;

        public GitHubOrganizationService(ILogger<GitHubOrganizationService> logger, IOptions<GitHubApiOptions> options, IMockDataService mockDataService)
        {
            _logger = logger;
            _options = options.Value;
            _mockDataService = mockDataService;
        }

        public async Task<OrganizationData> GetOrganizationDataAsync(string organizationLogin, IProgress<LoadingProgress>? progress = null)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var loadingProgress = new LoadingProgress();
            
            _logger.LogInformation("組織データ取得開始: {OrganizationLogin}, モックモード: {IsMockMode}", organizationLogin, SettingsProvider.MOCK_MODE);
            
            // モックモードの場合
            if (SettingsProvider.MOCK_MODE.Equals("1"))
            {
                _logger.LogInformation("モックモードでデータを生成中...");
                
                loadingProgress.UpdateStep(1, "Generating mock data...");
                progress?.Report(loadingProgress);
 
                // 少し待機してリアルなローディング体験を提供
                await Task.Delay(1000);
     
                var mockData = _mockDataService.GenerateMockOrganizationData();
                
                stopwatch.Stop();
                _logger.LogInformation("モックデータ生成完了 - メンバー数: {MemberCount}, 処理時間: {ElapsedMs}ms", 
                    mockData.AllMembers.Count, stopwatch.ElapsedMilliseconds);
     
                loadingProgress.Complete();
                progress?.Report(loadingProgress);
                return mockData;
            }
 
            await _dataLoadSemaphore.WaitAsync();
            
            try
            {
                if (_isDataLoaded && _cachedData != null)
                {
                    stopwatch.Stop();
                    _logger.LogInformation("既存のキャッシュデータを使用します (処理時間: {ElapsedMs}ms)", stopwatch.ElapsedMilliseconds);
                    loadingProgress.Complete();
                    progress?.Report(loadingProgress);
                    return _cachedData;
                }

                _logger.LogInformation("組織データを読み込み中: {OrganizationLogin}", organizationLogin);
                
                // Step 1: API connection test
                loadingProgress.UpdateStep(1, "Testing GitHub API connection...");
                progress?.Report(loadingProgress);
                
                var connectionTestStart = System.Diagnostics.Stopwatch.StartNew();
                var connectionTest = await TestApiConnectionAsync();
                connectionTestStart.Stop();
                _logger.LogInformation("API接続テスト完了 (処理時間: {ElapsedMs}ms)", connectionTestStart.ElapsedMilliseconds);
                
                if (!connectionTest.IsSuccess)
                {
                    stopwatch.Stop();
                    var result = new OrganizationData
                    {
                        ErrorMessage = connectionTest.ErrorMessage
                    };
                    loadingProgress.SetError(connectionTest.ErrorMessage ?? "API connection error");
                    progress?.Report(loadingProgress);
                    _logger.LogWarning("API接続テスト失敗 (総処理時間: {ElapsedMs}ms)", stopwatch.ElapsedMilliseconds);
                    return result;
                }
                
                var dataLoadStart = System.Diagnostics.Stopwatch.StartNew();
                var data = await LoadOrganizationDataAsync(organizationLogin, progress);
                dataLoadStart.Stop();
                _logger.LogInformation("組織データ読み込み完了 (処理時間: {ElapsedMs}ms)", dataLoadStart.ElapsedMilliseconds);
                
                if (data.AllMembers.Count > 0)
                {
                    data.RefreshTime = DateTime.Now;
                    _cachedData = data;
                    _isDataLoaded = true;
                }

                stopwatch.Stop();
                _logger.LogInformation("組織データ取得処理完了 - メンバー数: {MemberCount}, 総処理時間: {ElapsedMs}ms ({ElapsedSeconds:F2}秒)", 
                    data.AllMembers.Count, stopwatch.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds / 1000.0);

                loadingProgress.Complete();
                progress?.Report(loadingProgress);
                return data;
            }
            finally
            {
                _dataLoadSemaphore.Release();
            }
        }

        public async Task<OrganizationData> RefreshOrganizationDataAsync(string organizationLogin, IProgress<LoadingProgress>? progress = null)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var loadingProgress = new LoadingProgress();
            
            _logger.LogInformation("組織データ強制リフレッシュ開始: {OrganizationLogin}, モックモード: {IsMockMode}", organizationLogin, SettingsProvider.MOCK_MODE);
            
            // モックモードの場合
            if (SettingsProvider.MOCK_MODE.Equals("1"))
            {
                _logger.LogInformation("モックモードでデータを再生成中...");
                
                loadingProgress.UpdateStep(1, "Regenerating mock data...");
                progress?.Report(loadingProgress);
     
                // 少し待機してリアルなローディング体験を提供
                await Task.Delay(1500);
      
                var mockData = _mockDataService.GenerateMockOrganizationData();
    
                stopwatch.Stop();
                _logger.LogInformation("モックデータ再生成完了 - メンバー数: {MemberCount}, 処理時間: {ElapsedMs}ms", 
                    mockData.AllMembers.Count, stopwatch.ElapsedMilliseconds);
  
                loadingProgress.Complete();
                progress?.Report(loadingProgress);
                return mockData;
            }
  
            await _dataLoadSemaphore.WaitAsync();
   
            try
    {
          _logger.LogInformation("組織データを強制リフレッシュ中: {OrganizationLogin}", organizationLogin);
                
      // キャッシュをクリア
      _isDataLoaded = false;
    _cachedData = null;

         // Step 1: API接続テスト
         loadingProgress.UpdateStep(1, "Testing GitHub API connection...");
                progress?.Report(loadingProgress);

     var connectionTestStart = System.Diagnostics.Stopwatch.StartNew();
   var connectionTest = await TestApiConnectionAsync();
      connectionTestStart.Stop();
      _logger.LogInformation("API接続テスト完了 (処理時間: {ElapsedMs}ms)", connectionTestStart.ElapsedMilliseconds);

    if (!connectionTest.IsSuccess)
        {
        stopwatch.Stop();
     var result = new OrganizationData
       {
    ErrorMessage = connectionTest.ErrorMessage
        };
            loadingProgress.SetError(connectionTest.ErrorMessage ?? "API接続エラー");
    progress?.Report(loadingProgress);
               _logger.LogWarning("API接続テスト失敗 (総処理時間: {ElapsedMs}ms)", stopwatch.ElapsedMilliseconds);
      return result;
       }

     var dataLoadStart = System.Diagnostics.Stopwatch.StartNew();
        var data = await LoadOrganizationDataAsync(organizationLogin, progress);
        dataLoadStart.Stop();
    _logger.LogInformation("組織データ読み込み完了 (処理時間: {ElapsedMs}ms)", dataLoadStart.ElapsedMilliseconds);
     
    if (data.AllMembers.Count > 0)
   {
     data.RefreshTime = DateTime.Now;
 _cachedData = data;
    _isDataLoaded = true;
            }

     stopwatch.Stop();
     _logger.LogInformation("組織データリフレッシュ処理完了 - メンバー数: {MemberCount}, 総処理時間: {ElapsedMs}ms ({ElapsedSeconds:F2}秒)", 
   data.AllMembers.Count, stopwatch.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds / 1000.0);

    loadingProgress.Complete();
         progress?.Report(loadingProgress);
             return data;
 }
  finally
            {
            _dataLoadSemaphore.Release();
     }
        }

        private async Task<(bool IsSuccess, string? ErrorMessage)> TestApiConnectionAsync()
        {
            try
            {
                _logger.LogInformation("GitHub API接続テスト開始");
                
                var options = new GraphQLHttpClientOptions { EndPoint = new Uri(SettingsProvider.APIURL) };
                using var client = new GraphQLHttpClient(options, new NewtonsoftJsonSerializer());
                ConfigureHttpClient(client.HttpClient);

                // シンプルなクエリでAPIの接続とトークンの有効性をテスト
                const string testQuery = @"
                    query {
                        viewer {
                            login
                        }
                    }";

                var request = new GraphQLRequest { Query = testQuery };
                var response = await client.SendQueryAsync<ViewerResponse>(request);

                if (response.Errors?.Length > 0)
                {
                    var errorMsg = string.Join(", ", response.Errors.Select(e => e.Message));
                    _logger.LogError("API接続テストエラー: {ErrorMessage}", errorMsg);
                    return (false, $"GitHub API接続エラー: {errorMsg}");
                }

                if (response.Data?.Viewer != null)
                {
                    _logger.LogInformation("API接続テスト成功 - 認証ユーザー: {UserLogin}", response.Data.Viewer.Login);
                    return (true, null);
                }

                _logger.LogWarning("API接続テスト: viewerデータが取得できませんでした");
                return (false, "GitHub APIトークンが無効または権限不足の可能性があります");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API接続テスト中にエラーが発生");
                return (false, $"GitHub API接続テストエラー: {ex.Message}");
            }
        }

        private async Task<(bool OrganizationExists, string? ErrorMessage)> TestOrganizationAccessAsync(string organizationLogin)
        {
            try
            {
                _logger.LogInformation("組織アクセステスト開始: {OrganizationLogin}", organizationLogin);
                
                var options = new GraphQLHttpClientOptions { EndPoint = new Uri(SettingsProvider.APIURL) };
                using var client = new GraphQLHttpClient(options, new NewtonsoftJsonSerializer());
                ConfigureHttpClient(client.HttpClient);

                // 組織の基本情報だけを取得するクエリ
                const string orgTestQuery = @"
                    query ($org: String!) {
                        organization(login: $org) {
                            name
                            login
                            viewerCanAdminister
                            viewerIsAMember
                        }
                    }";

                var request = new GraphQLRequest 
                { 
                    Query = orgTestQuery,
                    Variables = new { org = organizationLogin }
                };
                
                var response = await client.SendQueryAsync<OrganizationTestResponse>(request);

                if (response.Errors?.Length > 0)
                {
                    var errorMsg = string.Join(", ", response.Errors.Select(e => e.Message));
                    _logger.LogError("組織アクセステストエラー: {ErrorMessage}", errorMsg);
                    return (false, $"組織アクセスエラー: {errorMsg}");
                }

                if (response.Data?.Organization == null)
                {
                    _logger.LogWarning("組織が見つからない、またはアクセス権限がありません: {OrganizationLogin}", organizationLogin);
                    return (false, $"組織 '{organizationLogin}' が見つかりません、またはアクセス権限がありません。");
                }

                var org = response.Data.Organization;
                _logger.LogInformation("組織アクセステスト成功 - 組織名: {OrgName}, メンバー: {IsMember}, 管理者: {IsAdmin}", 
                    org.Name, org.ViewerIsAMember, org.ViewerCanAdminister);
                
                if (!org.ViewerIsAMember)
                {
                    return (false, $"組織 '{organizationLogin}' のメンバーではないため、メンバー情報にアクセスできません。");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "組織アクセステスト中にエラーが発生");
                return (false, $"組織アクセステストエラー: {ex.Message}");
            }
        }

        public OrganizationData? GetCachedOrganizationData()
        {
            return _cachedData;
        }

        private async Task<OrganizationData> LoadOrganizationDataAsync(string organizationLogin, IProgress<LoadingProgress>? progress = null)
        {
            var totalStopwatch = System.Diagnostics.Stopwatch.StartNew();
            var result = new OrganizationData();
            var loadingProgress = new LoadingProgress();
            
            try
            {
                _logger.LogInformation("GraphQL APIを使用してデータを読み込み開始");
                _logger.LogInformation("組織名: {OrganizationLogin}, APIエンドポイント: {ApiUrl}", organizationLogin, SettingsProvider.APIURL);

                // Step 2: Organization access test
                loadingProgress.UpdateStep(2, "Verifying organization access permissions...");
                progress?.Report(loadingProgress);
                
                var orgTestStopwatch = System.Diagnostics.Stopwatch.StartNew();
                var orgTest = await TestOrganizationAccessAsync(organizationLogin);
                orgTestStopwatch.Stop();
                _logger.LogInformation("組織アクセステスト完了 (処理時間: {ElapsedMs}ms)", orgTestStopwatch.ElapsedMilliseconds);
                
                if (!orgTest.OrganizationExists)
                {
                    totalStopwatch.Stop();
                    result.ErrorMessage = orgTest.ErrorMessage ?? $"組織 '{organizationLogin}' にアクセスできません。";
                    loadingProgress.SetError(result.ErrorMessage);
                    progress?.Report(loadingProgress);
                    _logger.LogWarning("組織アクセステスト失敗 (処理時間: {ElapsedMs}ms)", totalStopwatch.ElapsedMilliseconds);
                    return result;
                }

                var options = new GraphQLHttpClientOptions { EndPoint = new Uri(SettingsProvider.APIURL) };
                using var client = new GraphQLHttpClient(options, new NewtonsoftJsonSerializer());

                ConfigureHttpClient(client.HttpClient);

                // Step 3: Basic member information retrieval
                loadingProgress.UpdateStep(3, "Retrieving member list...");
                progress?.Report(loadingProgress);

                // まず基本的なメンバー情報のみを取得（コントリビューション情報は除外）
                // 100件ずつ取得に変更（デフォルトの50件から増加）
                const string basicMembersQuery = @"
                    query ($org: String!, $cursor: String) {
                        organization(login: $org) {
                            name
                            membersWithRole(first: 100, after: $cursor) {
                                pageInfo { 
                                    hasNextPage 
                                    endCursor 
                                }
                                nodes {
                                    login
                                    name
                                    email
                                    avatarUrl
                                }
                            }
                        }
                    }";

                var basicMembersStopwatch = System.Diagnostics.Stopwatch.StartNew();
                await FetchBasicMembersWithRetryAsync(client, basicMembersQuery, organizationLogin, result, progress, loadingProgress);
                basicMembersStopwatch.Stop();
                _logger.LogInformation("基本メンバー情報取得完了 - {MemberCount}人 (処理時間: {ElapsedMs}ms)", 
                    result.AllMembers.Count, basicMembersStopwatch.ElapsedMilliseconds);
                
                if (result.AllMembers.Count == 0)
                {
                    var errorMessage = string.IsNullOrEmpty(result.OrganizationName)
                        ? $"組織 '{organizationLogin}' が見つかりません。組織名またはアクセス権限を確認してください。"
                        : $"組織 '{result.OrganizationName}' にアクセス可能なメンバーが見つかりません。";
                    
                    result.ErrorMessage = errorMessage;
                    totalStopwatch.Stop();
                    loadingProgress.SetError(errorMessage);
                    progress?.Report(loadingProgress);
                    _logger.LogWarning("{ErrorMessage} (処理時間: {ElapsedMs}ms)", errorMessage, totalStopwatch.ElapsedMilliseconds);
                    return result;
                }

                // 大量メンバーの場合の警告
                if (result.AllMembers.Count >= 3000)
                {
                    _logger.LogWarning("大量のメンバー({MemberCount}人)が検出されました。コントリビューション情報の取得に時間がかかる可能性があります。", 
                        result.AllMembers.Count);
                }

                // Step 4: Contribution information retrieval
                loadingProgress.UpdateStep(4, "Retrieving contribution information...", result.AllMembers.Count);
                progress?.Report(loadingProgress);

                // 次にコントリビューション情報を段階的に取得
                _logger.LogInformation("コントリビューション情報を取得開始: {MemberCount}人", result.AllMembers.Count);
                var contributionsStopwatch = System.Diagnostics.Stopwatch.StartNew();
                await FetchContributionsForMembersAsync(client, result.AllMembers, progress, loadingProgress);
                contributionsStopwatch.Stop();
                _logger.LogInformation("コントリビューション情報取得完了 (処理時間: {ElapsedMs}ms)", contributionsStopwatch.ElapsedMilliseconds);

                var rankingStopwatch = System.Diagnostics.Stopwatch.StartNew();
                CalculateRankings(result);
                rankingStopwatch.Stop();
                _logger.LogInformation("ランキング計算完了 (処理時間: {ElapsedMs}ms)", rankingStopwatch.ElapsedMilliseconds);
                
                totalStopwatch.Stop();
                _logger.LogInformation("データ読み込み成功: {MemberCount}人, 総処理時間: {ElapsedMs}ms ({ElapsedSeconds:F2}秒)", 
                    result.AllMembers.Count, totalStopwatch.ElapsedMilliseconds, totalStopwatch.ElapsedMilliseconds / 1000.0);
            }
            catch (Exception ex)
            {
                totalStopwatch.Stop();
                _logger.LogError(ex, "組織データ読み込みエラー (処理時間: {ElapsedMs}ms)", totalStopwatch.ElapsedMilliseconds);
                result.ErrorMessage = $"データ読み込みエラー: {ex.Message}";
                loadingProgress.SetError(result.ErrorMessage);
                progress?.Report(loadingProgress);
            }

            return result;
        }

        private void ConfigureHttpClient(HttpClient httpClient)
        {
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SettingsProvider.PAT);
            httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("GitHubEnhanceApp", "1.0"));
            httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
            
            _logger.LogInformation("HTTPクライアント設定完了 - トークン先頭4文字: {TokenPrefix}..., UserAgent: GitHubEnhanceApp/1.0", 
                SettingsProvider.PAT?.Substring(0, Math.Min(4, SettingsProvider.PAT.Length)) ?? "N/A");
        }

        private async Task FetchBasicMembersWithRetryAsync(GraphQLHttpClient client, string gql, string orgLogin, OrganizationData result, IProgress<LoadingProgress>? progress = null, LoadingProgress? loadingProgress = null)
        {
            string? cursor = null;
            bool hasNext = false;
            int pageCount = 0;

            result.AllMembers.Clear();
            result.OrganizationName = "";

            do
            {
                int retryCount = 0;
                bool success = false;

                while (!success && retryCount < _options.MaxRetries)
                {
                    try
                    {
                        var request = new GraphQLRequest
                        {
                            Query = gql,
                            Variables = new { org = orgLogin, cursor }
                        };

                        _logger.LogInformation("基本メンバー情報取得 - ページ{PageCount}, リトライ{RetryCount} (現在の合計: {CurrentTotal}人)", 
                            pageCount + 1, retryCount + 1, result.AllMembers.Count);
                        var response = await client.SendQueryAsync<BasicOrgResponse>(request);

                        if (response.Errors?.Length > 0)
                        {
                            var errorMsg = string.Join(", ", response.Errors.Select(e => $"{e.Message} (Type: {e.GetType().Name})"));
                            _logger.LogError("GraphQLエラー (基本メンバー情報): {ErrorMessage}", errorMsg);
                            
                            result.ErrorMessage = $"GitHub API エラー: {errorMsg}";
                            return;
                        }

                        if (response.Data?.Organization == null)
                        {
                            _logger.LogWarning("組織データが null です - 組織名: {OrgLogin}", orgLogin);
                            result.ErrorMessage = $"組織 '{orgLogin}' が見つかりません。組織が存在するか、トークンに適切な権限があるかを確認してください。";
                            return;
                        }

                        var data = response.Data.Organization;
                        result.OrganizationName = data.Name ?? orgLogin;
                        
                        if (data.MembersWithRole?.Nodes != null)
                        {
                            var newMembers = data.MembersWithRole.Nodes.Where(n => n != null).Select(n => new OrgResponse.MemberNodeObject
                            {
                                Login = n.Login,
                                Name = n.Name,
                                Email = n.Email,
                                AvatarUrl = n.AvatarUrl,
                                Contributions = new OrgResponse.ContributionsObject() // 空のコントリビューション情報で初期化
                            }).ToList();
                            
                            result.AllMembers.AddRange(newMembers);
                            _logger.LogInformation("ページ{PageCount}: {NewMemberCount}人追加 (合計: {TotalCount}人)", 
                                pageCount + 1, newMembers.Count, result.AllMembers.Count);

                            // プログレス更新
                            if (loadingProgress != null && progress != null)
                            {
                                loadingProgress.CurrentStepDescription = $"Retrieving member list... ({result.AllMembers.Count} members retrieved)";
                                progress.Report(loadingProgress);
                            }
                        }

                        hasNext = data.MembersWithRole?.PageInfo?.HasNextPage ?? false;
                        cursor = data.MembersWithRole?.PageInfo?.EndCursor;
                        
                        pageCount++;
                        success = true;
                        
                        // 大量データの場合の進捗ログ
                        if (pageCount % 10 == 0)
                        {
                            _logger.LogInformation("進捗: {PageCount}ページ処理完了 (合計メンバー数: {TotalMembers}人)", 
                                pageCount, result.AllMembers.Count);
                        }
                    }
                    catch (Exception ex)
                    {
                        retryCount++;
                        _logger.LogWarning(ex, "基本メンバー情報取得エラー (リトライ {RetryCount}/{MaxRetries}) - 詳細: {ExceptionType}: {ExceptionMessage}", 
                            retryCount, _options.MaxRetries, ex.GetType().Name, ex.Message);
                        
                        if (retryCount >= _options.MaxRetries)
                        {
                            throw;
                        }
                        
                        await Task.Delay(_options.RetryDelayMs * retryCount);
                    }
                }

                // Rate Limit対策のため、ページ間で少し待機
                if (hasNext)
                {
                    await Task.Delay(200); // 200ms待機
                }

            } while (hasNext && pageCount < _options.MaxPages);
            
            // 最終結果のログ出力
            _logger.LogInformation("基本メンバー情報取得完了 - 総ページ数: {TotalPages}, 総メンバー数: {TotalMembers}人", 
                pageCount, result.AllMembers.Count);
            
            if (pageCount >= _options.MaxPages && hasNext)
            {
                _logger.LogWarning("最大ページ数({MaxPages})に達しました。まだ取得可能なデータがある可能性があります。", _options.MaxPages);
            }
        }

        private async Task FetchContributionsForMembersAsync(GraphQLHttpClient client, List<OrgResponse.MemberNodeObject> members, IProgress<LoadingProgress>? progress = null, LoadingProgress? loadingProgress = null)
        {
            var totalStopwatch = System.Diagnostics.Stopwatch.StartNew();
            const int batchSize = 5; // GraphQLクエリで一度に処理するメンバー数（Rate Limit軽減のため5人に設定）
            var totalMembers = members.Count;
            var totalBatches = (totalMembers + batchSize - 1) / batchSize;
            
            _logger.LogInformation("コントリビューション情報バッチ取得開始 - 総メンバー数: {TotalMembers}, バッチサイズ: {BatchSize}, 総バッチ数: {TotalBatches}", 
                totalMembers, batchSize, totalBatches);
            
            // 大量データの場合の推定時間を計算
            if (totalMembers > 1000)
            {
                var estimatedMinutes = totalBatches * 2.5 / 60; // バッチ間隔2秒 + 処理時間0.5秒の概算
                _logger.LogInformation("推定処理時間: 約{EstimatedMinutes:F1}分", estimatedMinutes);
            }
            
            int processedMembers = 0;
            
            for (int i = 0; i < totalMembers; i += batchSize)
            {
                var batchStopwatch = System.Diagnostics.Stopwatch.StartNew();
                var batch = members.Skip(i).Take(batchSize).ToList();
                var batchNumber = i / batchSize + 1;
                
                await FetchContributionsBatchAsync(client, batch, batchNumber, totalBatches);
                
                batchStopwatch.Stop();
                
                processedMembers += batch.Count;
                
                // プログレス更新
                if (loadingProgress != null && progress != null)
                {
                    loadingProgress.UpdateProgress(processedMembers);
                    var progressPercent = (double)processedMembers / totalMembers * 100;
                    loadingProgress.CurrentStepDescription = $"Retrieving contribution information... ({processedMembers}/{totalMembers} members completed, {progressPercent:F1}%)";
                    progress.Report(loadingProgress);
                }
                
                // 進捗ログの頻度を調整（大量データの場合は10バッチごと）
                var logInterval = totalBatches > 100 ? 10 : 1;
                if (batchNumber % logInterval == 0 || batchNumber == totalBatches)
                {
                    var progressPercent = (double)batchNumber / totalBatches * 100;
                    _logger.LogInformation("バッチ {BatchNumber}/{TotalBatches} 処理完了 ({Progress:F1}%) (処理時間: {ElapsedMs}ms)", 
                        batchNumber, totalBatches, progressPercent, batchStopwatch.ElapsedMilliseconds);
                }
                
                // リクエスト間隔を空ける（Rate Limit対策）
                if (i + batchSize < totalMembers)
                {
                    if (totalBatches <= 50)
                    {
                        await Task.Delay(2000); // 少数の場合は2秒待機
                    }
                    else
                    {
                        await Task.Delay(1500); // 大量データの場合は1.5秒に短縮（バランス調整）
                    }
                }
            }
            
            totalStopwatch.Stop();
            _logger.LogInformation("全コントリビューション情報取得完了 - 総バッチ数: {TotalBatches}, 総処理時間: {ElapsedMs}ms ({ElapsedSeconds:F2}秒)", 
                totalBatches, totalStopwatch.ElapsedMilliseconds, totalStopwatch.ElapsedMilliseconds / 1000.0);
        }

        private async Task FetchContributionsBatchAsync(GraphQLHttpClient client, List<OrgResponse.MemberNodeObject> memberBatch, int batchNumber, int totalBatches)
        {
            var batchStopwatch = System.Diagnostics.Stopwatch.StartNew();
            int retryCount = 0;
            bool success = false;

            while (!success && retryCount < _options.MaxRetries)
            {
                var attemptStopwatch = System.Diagnostics.Stopwatch.StartNew();
                
                try
                {
                    // 動的なGraphQLクエリを生成（バッチ内のユーザー数に応じて）
                    var queryBuilder = new System.Text.StringBuilder();
                    var variables = new Dictionary<string, object>();
                    
                    queryBuilder.AppendLine("query (");
                    
                    // クエリのパラメーター部分を構築
                    for (int i = 0; i < memberBatch.Count; i++)
                    {
                        queryBuilder.Append($"$login{i + 1}: String!");
                        if (i < memberBatch.Count - 1) queryBuilder.Append(", ");
                        variables[$"login{i + 1}"] = memberBatch[i].Login;
                    }
                    
                    queryBuilder.AppendLine(") {");
                    
                    // 各ユーザーのクエリ部分を構築
                    for (int i = 0; i < memberBatch.Count; i++)
                    {
                        queryBuilder.AppendLine($@"
                            user{i + 1}: user(login: $login{i + 1}) {{
                                login
                                contributionsCollection {{
                                    startedAt
                                    endedAt
                                    totalCommitContributions
                                    totalPullRequestContributions
                                    totalPullRequestReviewContributions
                                }}
                            }}");
                    }
                    
                    queryBuilder.AppendLine("}");

                    var request = new GraphQLRequest
                    {
                        Query = queryBuilder.ToString(),
                        Variables = variables
                    };

                    _logger.LogInformation("コントリビューション情報バッチ取得 - バッチ{BatchNumber}/{TotalBatches}, ユーザー数: {UserCount}, リトライ{RetryCount}", 
                        batchNumber, totalBatches, memberBatch.Count, retryCount + 1);

                    // バッチサイズに応じてレスポンス型を動的に処理
                    var response = await client.SendQueryAsync<object>(request);
                    
                    attemptStopwatch.Stop();

                    if (response.Errors?.Length > 0)
                    {
                        var errorMsg = string.Join(", ", response.Errors.Select(e => e.Message));
                        _logger.LogWarning("コントリビューション情報バッチ取得エラー (バッチ{BatchNumber}, 試行時間: {ElapsedMs}ms): {ErrorMessage}", 
                            batchNumber, attemptStopwatch.ElapsedMilliseconds, errorMsg);
                        // バッチ全体のエラーの場合は個別取得にフォールバック
                        await FetchContributionsIndividuallyAsync(client, memberBatch, batchNumber, totalBatches);
                        success = true;
                        continue;
                    }

                    if (response.Data != null)
                    {
                        // レスポンスデータを解析してメンバー情報を更新
                        await ProcessBatchResponseAsync(response.Data, memberBatch);
                        
                        _logger.LogInformation("バッチ{BatchNumber}: {UserCount}人のコントリビューション情報取得成功 (試行時間: {ElapsedMs}ms)", 
                            batchNumber, memberBatch.Count, attemptStopwatch.ElapsedMilliseconds);
                    }

                    success = true;
                }
                catch (Exception ex)
                {
                    attemptStopwatch.Stop();
                    retryCount++;
                    _logger.LogWarning(ex, "コントリビューション取得エラー (バッチ{BatchNumber}, リトライ {RetryCount}/{MaxRetries}, 試行時間: {ElapsedMs}ms)", 
                        batchNumber, retryCount, _options.MaxRetries, attemptStopwatch.ElapsedMilliseconds);
                    
                    if (retryCount >= _options.MaxRetries)
                    {
                        batchStopwatch.Stop();
                        _logger.LogError("コントリビューション取得失敗 (バッチ{BatchNumber}) - 最大リトライ回数に達しました。個別取得にフォールバック (総試行時間: {ElapsedMs}ms)", 
                            batchNumber, batchStopwatch.ElapsedMilliseconds);
                        // 最終的に失敗した場合は個別取得にフォールバック
                        await FetchContributionsIndividuallyAsync(client, memberBatch, batchNumber, totalBatches);
                        break;
                    }
                    
                    await Task.Delay(_options.RetryDelayMs * retryCount);
                }
            }

            if (success)
            {
                batchStopwatch.Stop();
                _logger.LogDebug("バッチ{BatchNumber} 完了 (総処理時間: {ElapsedMs}ms)", batchNumber, batchStopwatch.ElapsedMilliseconds);
            }

            // バッチリクエスト間隔（Rate Limit対策）
            await Task.Delay(500); // 500ms待機
        }

        private async Task ProcessBatchResponseAsync(object responseData, List<OrgResponse.MemberNodeObject> memberBatch)
        {
            try
            {
                var responseJson = Newtonsoft.Json.JsonConvert.SerializeObject(responseData);
                var dynamicResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(responseJson);

                if (dynamicResponse != null)
                {
                    for (int i = 0; i < memberBatch.Count; i++)
                    {
                        var userKey = $"user{i + 1}";
                        if (dynamicResponse.ContainsKey(userKey) && dynamicResponse[userKey] != null)
                        {
                            var userDataJson = Newtonsoft.Json.JsonConvert.SerializeObject(dynamicResponse[userKey]);
                            var userData = Newtonsoft.Json.JsonConvert.DeserializeObject<BatchContributionsResponse.UserObject>(userDataJson);
                            
                            if (userData?.ContributionsCollection != null)
                            {
                                var member = memberBatch[i];
                                var contributions = userData.ContributionsCollection;
                                
                                member.Contributions.StartedAt = contributions.StartedAt;
                                member.Contributions.EndedAt = contributions.EndedAt;
                                member.Contributions.TotalCommitContributions = contributions.TotalCommitContributions;
                                member.Contributions.TotalPullRequestContributions = contributions.TotalPullRequestContributions;
                                member.Contributions.TotalPullRequestReviewContributions = contributions.TotalPullRequestReviewContributions;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "バッチレスポンス処理エラー - 個別取得にフォールバック");
                await FetchContributionsIndividuallyAsync(null, memberBatch, 0, 0);
            }
        }

        // フォールバック用：個別取得メソッド
        private async Task FetchContributionsIndividuallyAsync(GraphQLHttpClient? client, List<OrgResponse.MemberNodeObject> memberBatch, int batchNumber, int totalBatches)
        {
            var fallbackStopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("個別取得モードでコントリビューション情報を取得 - バッチ{BatchNumber}, ユーザー数: {UserCount}", 
                batchNumber, memberBatch.Count);
            
            // クライアントが渡されていない場合は新しく作成
            GraphQLHttpClient? localClient = client;
            bool shouldDisposeClient = false;
            
            if (localClient == null)
            {
                var options = new GraphQLHttpClientOptions { EndPoint = new Uri(SettingsProvider.APIURL) };
                localClient = new GraphQLHttpClient(options, new NewtonsoftJsonSerializer());
                ConfigureHttpClient(localClient.HttpClient);
                shouldDisposeClient = true;
            }

            try
            {
                int processedUsers = 0;
                foreach (var member in memberBatch)
                {
                    var userStopwatch = System.Diagnostics.Stopwatch.StartNew();
                    int retryCount = 0;
                    bool success = false;

                    while (!success && retryCount < _options.MaxRetries)
                    {
                        try
                        {
                            const string contributionsQuery = @"
                                query ($login: String!) {
                                    user(login: $login) {
                                        contributionsCollection {
                                            startedAt
                                            endedAt
                                            totalCommitContributions
                                            totalPullRequestContributions
                                            totalPullRequestReviewContributions
                                        }
                                    }
                                }";

                            var request = new GraphQLRequest
                            {
                                Query = contributionsQuery,
                                Variables = new { login = member.Login }
                            };

                            _logger.LogDebug("個別取得 - ユーザー: {UserLogin}, リトライ{RetryCount}", member.Login, retryCount + 1);
                                
                            var response = await localClient.SendQueryAsync<UserContributionsResponse>(request);

                            if (response.Errors?.Length > 0)
                            {
                                var errorMsg = string.Join(", ", response.Errors.Select(e => e.Message));
                                _logger.LogWarning("個別取得エラー (ユーザー: {UserLogin}): {ErrorMessage}", member.Login, errorMsg);
                                success = true; // 個別ユーザーのエラーは無視して続行
                                continue;
                            }

                            if (response.Data?.User?.ContributionsCollection != null)
                            {
                                var contributions = response.Data.User.ContributionsCollection;
                                member.Contributions.StartedAt = contributions.StartedAt;
                                member.Contributions.EndedAt = contributions.EndedAt;
                                member.Contributions.TotalCommitContributions = contributions.TotalCommitContributions;
                                member.Contributions.TotalPullRequestContributions = contributions.TotalPullRequestContributions;
                                member.Contributions.TotalPullRequestReviewContributions = contributions.TotalPullRequestReviewContributions;
                            }

                            success = true;
                            processedUsers++;
                        }
                        catch (Exception ex)
                        {
                            retryCount++;
                            _logger.LogWarning(ex, "個別取得エラー (ユーザー: {UserLogin}, リトライ {RetryCount}/{MaxRetries})", 
                                member.Login, retryCount, _options.MaxRetries);
                            
                            if (retryCount >= _options.MaxRetries)
                            {
                                _logger.LogError("個別取得失敗 (ユーザー: {UserLogin}) - 最大リトライ回数に達しました", member.Login);
                                break;
                            }
                            
                            await Task.Delay(_options.RetryDelayMs * retryCount);
                        }
                    }

                    userStopwatch.Stop();
                    if (success)
                    {
                        _logger.LogDebug("ユーザー {UserLogin} 個別取得完了 (処理時間: {ElapsedMs}ms)", 
                            member.Login, userStopwatch.ElapsedMilliseconds);
                    }

                    // 個別リクエスト間隔（Rate Limit対策）
                    await Task.Delay(300); // 300ms待機
                }
                
                fallbackStopwatch.Stop();
                _logger.LogInformation("個別取得モード完了 - バッチ{BatchNumber}: {ProcessedUsers}/{TotalUsers}人処理完了 (総処理時間: {ElapsedMs}ms)", 
                    batchNumber, processedUsers, memberBatch.Count, fallbackStopwatch.ElapsedMilliseconds);
            }
            finally
            {
                if (shouldDisposeClient && localClient != null)
                {
                    localClient.Dispose();
                }
            }
        }

        private void CalculateRankings(OrganizationData data)
        {
            var rankingStopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            if (data.AllMembers.Count == 0)
            {
                _logger.LogInformation("メンバーが0人のためランキング計算をスキップ");
                return;
            }

            _logger.LogInformation("{MemberCount}人のランキング計算開始", data.AllMembers.Count);
            
            var commitStopwatch = System.Diagnostics.Stopwatch.StartNew();
            data.CommitRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalCommitContributions ?? 0);
            commitStopwatch.Stop();
            
            var prStopwatch = System.Diagnostics.Stopwatch.StartNew();
            data.PrRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalPullRequestContributions ?? 0);
            prStopwatch.Stop();
            
            var reviewStopwatch = System.Diagnostics.Stopwatch.StartNew();
            data.ReviewRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalPullRequestReviewContributions ?? 0);
            reviewStopwatch.Stop();
            
            var totalStopwatch = System.Diagnostics.Stopwatch.StartNew();
            data.TotalRanking = CreateRanking(data.AllMembers, m => 
                (m.Contributions?.TotalCommitContributions ?? 0) + 
                (m.Contributions?.TotalPullRequestContributions ?? 0) + 
                (m.Contributions?.TotalPullRequestReviewContributions ?? 0));
            totalStopwatch.Stop();
                
            rankingStopwatch.Stop();
            _logger.LogInformation("ランキング計算完了 (Top1: {TopMember}) - " +
                "Commit: {CommitMs}ms, PR: {PrMs}ms, Review: {ReviewMs}ms, Total: {TotalMs}ms, " +
                "総計算時間: {ElapsedMs}ms", 
                data.TotalRanking.FirstOrDefault()?.Member?.Login ?? "N/A",
                commitStopwatch.ElapsedMilliseconds,
                prStopwatch.ElapsedMilliseconds,
                reviewStopwatch.ElapsedMilliseconds,
                totalStopwatch.ElapsedMilliseconds,
                rankingStopwatch.ElapsedMilliseconds);
        }

        private static List<MemberRanking> CreateRanking(List<OrgResponse.MemberNodeObject> members, Func<OrgResponse.MemberNodeObject, int> scoreSelector)
        {
            return members
                .Where(m => m != null && !string.IsNullOrEmpty(m.Login))
                .OrderByDescending(scoreSelector)
                .Select((m, index) => new MemberRanking
                {
                    Rank = index + 1,
                    Member = m,
                    Score = scoreSelector(m)
                })
                .ToList();
        }
    }
}