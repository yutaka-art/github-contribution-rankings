using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class BatchContributionsResponse
    {
        [JsonProperty("user1")]
        public UserObject? User1 { get; set; }

        [JsonProperty("user2")]
        public UserObject? User2 { get; set; }

        [JsonProperty("user3")]
        public UserObject? User3 { get; set; }

        [JsonProperty("user4")]
        public UserObject? User4 { get; set; }

        [JsonProperty("user5")]
        public UserObject? User5 { get; set; }

        public class UserObject
        {
            [JsonProperty("login")]
            public string? Login { get; set; }

            [JsonProperty("contributionsCollection")]
            public ContributionsObject? ContributionsCollection { get; set; }
        }

        public class ContributionsObject
        {
            [JsonProperty("startedAt")]
            public DateTime StartedAt { get; set; }

            [JsonProperty("endedAt")]
            public DateTime EndedAt { get; set; }

            [JsonProperty("totalCommitContributions")]
            public int TotalCommitContributions { get; set; }

            [JsonProperty("totalPullRequestContributions")]
            public int TotalPullRequestContributions { get; set; }

            [JsonProperty("totalPullRequestReviewContributions")]
            public int TotalPullRequestReviewContributions { get; set; }
        }

        // ヘルパーメソッド：すべてのユーザーデータを取得
        public IEnumerable<UserObject> GetAllUsers()
        {
            var users = new[] { User1, User2, User3, User4, User5 };
            return users.Where(u => u != null && u.ContributionsCollection != null);
        }
    }
}