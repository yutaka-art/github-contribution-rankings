using GitHubEnhanceWeb.Components.Shared.Rankings;
using GitHubEnhanceWeb.Models;

namespace GitHubEnhanceWeb.Services
{
    public interface IMockDataService
    {
  OrganizationData GenerateMockOrganizationData();
    }

  public class MockDataService : IMockDataService
    {
     private readonly ILogger<MockDataService> _logger;
        private readonly Random _random;

      public MockDataService(ILogger<MockDataService> logger)
     {
            _logger = logger;
            _random = new Random();
        }

        public OrganizationData GenerateMockOrganizationData()
        {
          _logger.LogInformation("モックデータ生成開始");

            var organizationData = new OrganizationData
    {
         OrganizationName = "OctoCat",
              RefreshTime = DateTime.Now,
    AllMembers = GenerateMockMembers()
            };

     // ランキングを計算
       CalculateRankings(organizationData);

    _logger.LogInformation("モックデータ生成完了 - メンバー数: {MemberCount}", organizationData.AllMembers.Count);
         return organizationData;
        }

      private List<OrgResponse.MemberNodeObject> GenerateMockMembers()
        {
         var mockMembers = new List<OrgResponse.MemberNodeObject>();

            // 架空のメンバー10名のデータ
  var memberData = new[]
     {
                new { Login = "octocat-dev1", Name = "Alice Cooper", CommitBase = 150, PrBase = 25, ReviewBase = 40 },
      new { Login = "octocat-dev2", Name = "Bob Wilson", CommitBase = 120, PrBase = 30, ReviewBase = 35 },
      new { Login = "octocat-dev3", Name = "Charlie Brown", CommitBase = 200, PrBase = 20, ReviewBase = 50 },
         new { Login = "octocat-dev4", Name = "Diana Prince", CommitBase = 180, PrBase = 35, ReviewBase = 45 },
      new { Login = "octocat-dev5", Name = "Edward Smith", CommitBase = 90, PrBase = 15, ReviewBase = 20 },
             new { Login = "octocat-dev6", Name = "Fiona Green", CommitBase = 160, PrBase = 28, ReviewBase = 38 },
       new { Login = "octocat-dev7", Name = "George Taylor", CommitBase = 140, PrBase = 22, ReviewBase = 42 },
                new { Login = "octocat-dev8", Name = "Helen Davis", CommitBase = 110, PrBase = 18, ReviewBase = 30 },
        new { Login = "octocat-dev9", Name = "Ivan Johnson", CommitBase = 170, PrBase = 32, ReviewBase = 48 },
         new { Login = "octocat-dev10", Name = "Julia White", CommitBase = 130, PrBase = 26, ReviewBase = 36 }
    };

            foreach (var member in memberData)
     {
           // コントリビューション数にランダムな変動を加える（±30%）
     var commitVariation = _random.Next(-30, 31) / 100.0;
          var prVariation = _random.Next(-30, 31) / 100.0;
 var reviewVariation = _random.Next(-30, 31) / 100.0;

          var commitContributions = Math.Max(0, (int)(member.CommitBase * (1 + commitVariation)));
          var prContributions = Math.Max(0, (int)(member.PrBase * (1 + prVariation)));
     var reviewContributions = Math.Max(0, (int)(member.ReviewBase * (1 + reviewVariation)));

 mockMembers.Add(new OrgResponse.MemberNodeObject
        {
   Login = member.Login,
 Name = member.Name,
  Email = $"{member.Login}@octocat.com",
        AvatarUrl = $"https://avatars.githubusercontent.com/{member.Login}",
            Contributions = new OrgResponse.ContributionsObject
 {
             StartedAt = DateTime.Now.AddYears(-1),
       EndedAt = DateTime.Now,
       TotalCommitContributions = commitContributions,
          TotalPullRequestContributions = prContributions,
  TotalPullRequestReviewContributions = reviewContributions
             }
        });

    _logger.LogDebug("モックメンバー生成: {Login} - Commits: {Commits}, PRs: {PRs}, Reviews: {Reviews}",
        member.Login, commitContributions, prContributions, reviewContributions);
    }

            return mockMembers;
      }

        private void CalculateRankings(OrganizationData data)
        {
            _logger.LogInformation("モックデータランキング計算開始");

            data.CommitRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalCommitContributions ?? 0);
  data.PrRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalPullRequestContributions ?? 0);
 data.ReviewRanking = CreateRanking(data.AllMembers, m => m.Contributions?.TotalPullRequestReviewContributions ?? 0);
      data.TotalRanking = CreateRanking(data.AllMembers, m =>
         (m.Contributions?.TotalCommitContributions ?? 0) +
        (m.Contributions?.TotalPullRequestContributions ?? 0) +
          (m.Contributions?.TotalPullRequestReviewContributions ?? 0));

     _logger.LogInformation("モックデータランキング計算完了 - トップメンバー: {TopMember}",
     data.TotalRanking.FirstOrDefault()?.Member?.Login ?? "N/A");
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