using GitHubEnhanceWeb.Components.Shared.Statistics;
using GitHubEnhanceWeb.Components.Shared.Rankings;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using GitHubEnhanceWeb.Models;
using GitHubEnhanceWeb.Services;

namespace GitHubEnhanceWeb.Components.Pages
{
    public partial class Rankings : ComponentBase, IDisposable
    {
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;
        [Inject] private IGitHubOrganizationService GitHubOrganizationService { get; set; } = default!;
        [Inject] private IOptions<GitHubApiOptions> GitHubApiOptions { get; set; } = default!;

        // インスタンス固有のデータ（表示用）
        private List<OrgResponse.MemberNodeObject> allMembers = new();
        private List<MemberRanking> commitRanking = new();
        private List<MemberRanking> prRanking = new();
        private List<MemberRanking> reviewRanking = new();
        private List<MemberRanking> totalRanking = new();
        
        // 状態管理
        private bool isLoading = true;
        private string? errorMessage;
        private string organizationName = "";
        private string selectedRankingType = "total";
        private string selectedViewType = "table";
        private DateTime? lastRefreshTime;
        private int displayCount = 10; // 表示件数のパラメータ

        // プログレス管理
        private LoadingProgress? loadingProgress;

        // 表示件数の選択肢
        private readonly int[] displayCountOptions = { 5, 10, 15, 20, 25, 50 };

        // デバッグ用
        private int instanceId = Random.Shared.Next(1000, 9999);
        private string debugInfo = "";

        protected override async Task OnInitializedAsync()
        {
            Console.WriteLine($"[Instance {instanceId}] OnInitializedAsync: 開始");
            
            try
            {
                isLoading = true;
                StateHasChanged();
                
                // 設定から組織名を取得
                var defaultOrganization = SettingsProvider.ORGANIZATION;
                
                // プログレス報告を設定
                var progress = new Progress<LoadingProgress>(progressInfo =>
                {
                    loadingProgress = progressInfo;
                    InvokeAsync(StateHasChanged);
                });
                
                // サービスからデータを取得
                var organizationData = await GitHubOrganizationService.GetOrganizationDataAsync(defaultOrganization, progress);
                
                // データをローカル変数にコピー
                LoadDataFromService(organizationData);
                
                debugInfo = $"完了: メンバー数={allMembers.Count}";
                Console.WriteLine($"[Instance {instanceId}] {debugInfo}");
            }
            catch (Exception ex)
            {
                errorMessage = $"初期化エラー: {ex.Message}";
                debugInfo = $"エラー: {ex.Message}";
                Console.WriteLine($"[Instance {instanceId}] {debugInfo}");
            }
            finally
            {
                isLoading = false;
                loadingProgress = null; // プログレス表示を非表示にする
                StateHasChanged();
            }
        }

        private void LoadDataFromService(OrganizationData organizationData)
        {
            allMembers = new List<OrgResponse.MemberNodeObject>(organizationData.AllMembers);
            organizationName = organizationData.OrganizationName;
            errorMessage = organizationData.ErrorMessage;
            commitRanking = new List<MemberRanking>(organizationData.CommitRanking);
            prRanking = new List<MemberRanking>(organizationData.PrRanking);
            reviewRanking = new List<MemberRanking>(organizationData.ReviewRanking);
            totalRanking = new List<MemberRanking>(organizationData.TotalRanking);
            lastRefreshTime = organizationData.RefreshTime == default ? null : organizationData.RefreshTime;
        }

        private List<MemberRanking> GetCurrentRanking()
        {
            return selectedRankingType switch
            {
                "commits" => commitRanking.Take(displayCount).ToList(),
                "prs" => prRanking.Take(displayCount).ToList(),
                "reviews" => reviewRanking.Take(displayCount).ToList(),
                _ => totalRanking.Take(displayCount).ToList()
            };
        }

        private string GetRankingTitle()
        {
            return selectedRankingType switch
            {
                "commits" => "Commit Contributions",
                "prs" => "Pull Request Contributions",
                "reviews" => "PR Review Contributions",
                _ => "Total Contributions"
            };
        }

        private ContributionStats GetContributionStats()
        {
            return new ContributionStats
            {
                TotalCommits = allMembers.Sum(m => m.Contributions?.TotalCommitContributions ?? 0),
                TotalPRs = allMembers.Sum(m => m.Contributions?.TotalPullRequestContributions ?? 0),
                TotalReviews = allMembers.Sum(m => m.Contributions?.TotalPullRequestReviewContributions ?? 0),
                ActiveMembers = allMembers.Count(m => (m.Contributions?.TotalCommitContributions ?? 0) > 0),
                TopCommitter = commitRanking.FirstOrDefault()?.Member,
                TopPRContributor = prRanking.FirstOrDefault()?.Member,
                TopReviewer = reviewRanking.FirstOrDefault()?.Member
            };
        }

        private object GetChartData()
        {
            var topContributors = GetCurrentRanking();
            return new
            {
                labels = topContributors.Select(r => GetShortDisplayName(r.Member)).ToArray(),
                commits = topContributors.Select(r => r.Member.Contributions?.TotalCommitContributions ?? 0).ToArray(),
                prs = topContributors.Select(r => r.Member.Contributions?.TotalPullRequestContributions ?? 0).ToArray(),
                reviews = topContributors.Select(r => r.Member.Contributions?.TotalPullRequestReviewContributions ?? 0).ToArray()
            };
        }

        private object GetPieChartData()
        {
            var stats = GetContributionStats();
            return new
            {
                labels = new[] { "Commits", "Pull Requests", "Reviews" },
                data = new[] { stats.TotalCommits, stats.TotalPRs, stats.TotalReviews }
            };
        }

        private string GetShortDisplayName(OrgResponse.MemberNodeObject member)
        {
            return string.IsNullOrEmpty(member.Name) ? member.Login : member.Name;
        }

        // イベントハンドラー
        private async Task OnRankingTypeChanged(string rankingType)
        {
            selectedRankingType = rankingType;
            StateHasChanged();
        }

        private async Task OnDisplayCountChanged(int newDisplayCount)
        {
            displayCount = newDisplayCount;
            StateHasChanged();
        }

        private async Task SwitchToTableView()
        {
            selectedViewType = "table";
            StateHasChanged();
        }

        private async Task SwitchToChartView()
        {
            selectedViewType = "chart";
            StateHasChanged();
        }

        // 手動リフレッシュメソッド（強制再読み込み）
        public async Task RefreshData()
        {
            try
            {
                Console.WriteLine($"[Instance {instanceId}] 強制リフレッシュ開始");
                
                isLoading = true;
                errorMessage = null;
                loadingProgress = null;
                StateHasChanged();

                // 設定から組織名を取得
                var defaultOrganization = SettingsProvider.ORGANIZATION;

                // プログレス報告を設定
                var progress = new Progress<LoadingProgress>(progressInfo =>
                {
                    loadingProgress = progressInfo;
                    InvokeAsync(StateHasChanged);
                });

                // サービスを使って強制リフレッシュ
                var organizationData = await GitHubOrganizationService.RefreshOrganizationDataAsync(defaultOrganization, progress);
                
                // データをローカル変数にコピー
                LoadDataFromService(organizationData);
            }
            catch (Exception ex)
            {
                errorMessage = $"リフレッシュエラー: {ex.Message}";
            }
            finally
            {
                isLoading = false;
                loadingProgress = null; // プログレス表示を非表示にする
                StateHasChanged();
            }
        }

        private string GetLastRefreshTimeDisplay()
        {
            if (lastRefreshTime.HasValue)
            {
                return $"Last updated: {lastRefreshTime.Value:yyyy/MM/dd HH:mm:ss}";
            }
            return "";
        }

        // デバッグ用メソッド
        public string GetDebugInfo()
        {
            return $"Instance {instanceId}: Members={allMembers.Count}, Loading={isLoading}, ServiceLoaded={GitHubOrganizationService.IsDataLoaded}, Error={errorMessage}";
        }

        public void Dispose()
        {
            // 特に何もしない（サービスは DIコンテナで管理）
        }
    }
}