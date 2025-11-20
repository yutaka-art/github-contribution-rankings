using GitHubEnhanceWeb.Models;

namespace GitHubEnhanceWeb.Components.Shared.Statistics
{
    public class ContributionStats
    {
        public int TotalCommits { get; set; }
        public int TotalPRs { get; set; }
        public int TotalReviews { get; set; }
        public int ActiveMembers { get; set; }
        public OrgResponse.MemberNodeObject? TopCommitter { get; set; }
        public OrgResponse.MemberNodeObject? TopPRContributor { get; set; }
        public OrgResponse.MemberNodeObject? TopReviewer { get; set; }
    }
}