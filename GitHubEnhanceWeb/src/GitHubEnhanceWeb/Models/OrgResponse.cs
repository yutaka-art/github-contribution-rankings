using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class OrgResponse
    {
        [JsonProperty("organization")]
        public OrganizationObject Organization { get; set; } = null!;

        public class OrganizationObject
        {
            [JsonProperty("name")]
            public string Name { get; set; } = "";

            [JsonProperty("membersWithRole")]
            public MembersConnectionObject MembersWithRole { get; set; } = null!;
        }

        public class MembersConnectionObject
        {
            [JsonProperty("pageInfo")]
            public PageInfoObject PageInfo { get; set; } = null!;

            [JsonProperty("nodes")]
            public List<MemberNodeObject> Nodes { get; set; } = new();
        }

        public class PageInfoObject
        {
            [JsonProperty("hasNextPage")]
            public bool HasNextPage { get; set; }

            [JsonProperty("endCursor")]
            public string? EndCursor { get; set; }
        }

        public class MemberNodeObject
        {
            [JsonProperty("login")]
            public string Login { get; set; } = "";

            [JsonProperty("name")]
            public string? Name { get; set; }

            [JsonProperty("email")]
            public string? Email { get; set; }

            [JsonProperty("avatarUrl")]
            public string? AvatarUrl { get; set; }

            [JsonProperty("contributionsCollection")]
            public ContributionsObject Contributions { get; set; } = null!;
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
