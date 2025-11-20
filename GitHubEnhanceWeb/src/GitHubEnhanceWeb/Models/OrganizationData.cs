using GitHubEnhanceWeb.Components.Shared.Rankings;

namespace GitHubEnhanceWeb.Models
{
    public class OrganizationData
    {
        public List<OrgResponse.MemberNodeObject> AllMembers { get; set; } = new();
        public string OrganizationName { get; set; } = "";
        public string? ErrorMessage { get; set; }
        public List<MemberRanking> CommitRanking { get; set; } = new();
        public List<MemberRanking> PrRanking { get; set; } = new();
        public List<MemberRanking> ReviewRanking { get; set; } = new();
        public List<MemberRanking> TotalRanking { get; set; } = new();
        public DateTime RefreshTime { get; set; }
    }
}
