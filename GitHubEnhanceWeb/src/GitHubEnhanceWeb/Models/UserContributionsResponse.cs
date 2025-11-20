using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class UserContributionsResponse
    {
        [JsonProperty("user")]
        public UserObject? User { get; set; }

        public class UserObject
        {
            [JsonProperty("contributionsCollection")]
            public ContributionsObject ContributionsCollection { get; set; } = null!;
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
    }
}