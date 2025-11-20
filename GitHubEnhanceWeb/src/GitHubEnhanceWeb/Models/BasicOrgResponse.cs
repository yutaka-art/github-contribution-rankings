using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class BasicOrgResponse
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
            public List<BasicMemberNodeObject> Nodes { get; set; } = new();
        }

        public class PageInfoObject
        {
            [JsonProperty("hasNextPage")]
            public bool HasNextPage { get; set; }

            [JsonProperty("endCursor")]
            public string? EndCursor { get; set; }
        }

        public class BasicMemberNodeObject
        {
            [JsonProperty("login")]
            public string Login { get; set; } = "";

            [JsonProperty("name")]
            public string? Name { get; set; }

            [JsonProperty("email")]
            public string? Email { get; set; }

            [JsonProperty("avatarUrl")]
            public string? AvatarUrl { get; set; }
        }
    }
}